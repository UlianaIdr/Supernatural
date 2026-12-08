using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class RiftSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SurfaceManager surfaceManager;
    [SerializeField] private RiftPositionGenerator positionGenerator;
    [SerializeField] private ScoreManager scoreManager;

    [Header("Standalone Testing")]
    [SerializeField] private bool autoStart = false;
    [SerializeField] private LevelDefinition testLevel;

    [Header("Placement Settings")]
    [SerializeField, Min(0f)]
    private float minRiftGap = 0.3f;

    [SerializeField, Min(1)]
    private int maxSpawnAttempts = 50;

    [SerializeField, Min(1f)]
    private float surfaceWaitTimeout = 30f;

    [Header("Generation Settings")]
    [SerializeField, Min(1)]
    private int generationRetries = 3;

    [SerializeField, Min(0f)]
    private float retryDelay = 0.5f;

    [Header("Level Statistics")]
    [SerializeField] private int currentLevel;
    [SerializeField] private int plannedRiftCount;
    [SerializeField] private int spawnedRiftCount;
    [SerializeField] private int closedRiftCount;
    [SerializeField] private int failedRiftCount;

    [Header("Generation State")]
    [SerializeField] private bool isSpawning;
    [SerializeField] private bool generationCompleted;
    [SerializeField] private bool generationFailed;

    [Header("Active Rifts")]
    [SerializeField]
    private List<RiftController> activeRifts = new();

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs = false;

    private readonly Dictionary<RiftController, float>
        riftRadii = new();

    private Coroutine spawnCoroutine;

    private LevelDefinition currentDefinition;

    public int CurrentLevel => currentLevel;
    public int PlannedRiftCount => plannedRiftCount;
    public int SpawnedRiftCount => spawnedRiftCount;
    public int ClosedRiftCount => closedRiftCount;
    public int FailedRiftCount => failedRiftCount;

    public int ActiveRiftCount => activeRifts.Count;

    public bool IsSpawning => isSpawning;
    public bool GenerationCompleted => generationCompleted;
    public bool GenerationFailed => generationFailed;

    public LevelDefinition CurrentDefinition =>
        currentDefinition;

    public event Action<RiftController> OnRiftSpawned;
    public event Action<RiftController> OnRiftClosed;

    public event Action<int> OnActiveRiftCountChanged;

    public event Action OnGenerationCompleted;
    public event Action OnAllRiftsClosed;

    public event Action<string> OnGenerationFailed;

    private void Awake()
    {
        if (surfaceManager == null)
        {
            surfaceManager =
                FindFirstObjectByType<SurfaceManager>();
        }

        if (positionGenerator == null)
        {
            positionGenerator =
                FindFirstObjectByType<RiftPositionGenerator>();
        }

        if (scoreManager == null)
        {
            scoreManager =
                FindFirstObjectByType<ScoreManager>();
        }
    }

    private void Start()
    {
        if (autoStart && testLevel != null)
        {
            StartLevel(testLevel);
        }
    }

    public void StartLevel(LevelDefinition definition)
    {
        StopSpawning();
        ClearRifts();
        ResetStatistics();

        currentDefinition = definition;

        if (definition == null)
        {
            FailGeneration("Level definition is missing.");
            return;
        }

        currentLevel = definition.levelNumber;
        plannedRiftCount = definition.riftCount;

        if (surfaceManager == null ||
            positionGenerator == null)
        {
            FailGeneration(
                "Required surface references are missing."
            );

            return;
        }

        List<RiftDefinition> spawnPlan =
            BuildSpawnPlan(definition);

        if (spawnPlan == null || spawnPlan.Count == 0)
        {
            FailGeneration(
                "Unable to create a valid rift spawn plan."
            );

            return;
        }

        isSpawning = true;

        spawnCoroutine = StartCoroutine(
            SpawnLevelRifts(spawnPlan)
        );
    }

    private List<RiftDefinition> BuildSpawnPlan(
        LevelDefinition definition)
    {
        List<RiftDefinition> availableRifts = new();

        HashSet<RiftType> addedTypes = new();

        if (definition.availableRifts == null)
            return null;

        foreach (RiftDefinition rift in
                 definition.availableRifts)
        {
            if (rift == null ||
                rift.riftPrefab == null ||
                rift.enemyPrefab == null)
            {
                return null;
            }

            if (addedTypes.Add(rift.riftType))
            {
                availableRifts.Add(rift);
            }
        }

        if (availableRifts.Count == 0 ||
            definition.riftCount <= 0)
        {
            return null;
        }

        List<RiftDefinition> spawnPlan = new();

        if (definition.guaranteeAllRiftTypes)
        {
            if (definition.riftCount <
                availableRifts.Count)
            {
                return null;
            }

            List<RiftDefinition> requiredRifts =
                new(availableRifts);

            ShuffleRifts(requiredRifts);

            spawnPlan.AddRange(requiredRifts);
        }

        while (spawnPlan.Count < definition.riftCount)
        {
            int index = UnityEngine.Random.Range(
                0,
                availableRifts.Count
            );

            spawnPlan.Add(availableRifts[index]);
        }

        return spawnPlan;
    }

    private void ShuffleRifts(
        List<RiftDefinition> rifts)
    {
        for (int i = rifts.Count - 1; i > 0; i--)
        {
            int index = UnityEngine.Random.Range(
                0,
                i + 1
            );

            RiftDefinition temporary = rifts[i];

            rifts[i] = rifts[index];
            rifts[index] = temporary;
        }
    }

    private IEnumerator SpawnLevelRifts(
        List<RiftDefinition> spawnPlan)
    {
        yield return null;

        float waitTime = 0f;

        while (!surfaceManager.IsReady)
        {
            waitTime += Time.unscaledDeltaTime;

            if (waitTime >= surfaceWaitTimeout)
            {
                FailGeneration(
                    "Room surface detection timed out."
                );

                yield break;
            }

            yield return null;
        }

        if (showDebugLogs)
        {
            Debug.Log(
                $"Starting level {currentLevel}. " +
                $"Planned rifts: {spawnPlan.Count}"
            );
        }

        for (int i = 0; i < spawnPlan.Count; i++)
        {
            RiftDefinition definition = spawnPlan[i];

            bool spawned = false;

            for (int retry = 0;
                 retry < generationRetries;
                 retry++)
            {
                if (TrySpawnRift(definition))
                {
                    spawned = true;
                    break;
                }

                if (retry < generationRetries - 1)
                {
                    yield return new WaitForSeconds(
                        retryDelay
                    );
                }
            }

            if (!spawned)
            {
                failedRiftCount++;

                FailGeneration(
                    $"Unable to place rift: " +
                    $"{definition.riftName}"
                );

                yield break;
            }

            if (i < spawnPlan.Count - 1)
            {
                yield return new WaitForSeconds(
                    currentDefinition.riftSpawnDelay
                );
            }
        }

        isSpawning = false;
        generationCompleted = true;
        generationFailed = false;

        spawnCoroutine = null;

        OnGenerationCompleted?.Invoke();

        CheckAllRiftsClosed();

        if (showDebugLogs)
        {
            Debug.Log(
                $"Level {currentLevel} generation completed. " +
                $"Spawned: {spawnedRiftCount}"
            );
        }
    }

    private bool TrySpawnRift(
        RiftDefinition definition)
    {
        float radius =
            definition.riftSize.magnitude * 0.5f;

        for (int attempt = 0;
             attempt < maxSpawnAttempts;
             attempt++)
        {
            bool positionFound =
                positionGenerator.TryGeneratePosition(
                    definition.surfaceType,
                    definition.riftSize,
                    out Vector3 position,
                    out Quaternion rotation
                );

            if (!positionFound)
                continue;

            if (!IsPositionAvailable(
                    position,
                    radius))
            {
                continue;
            }

            GameObject instance = Instantiate(
                definition.riftPrefab,
                position,
                rotation
            );

            RiftController controller =
                instance.GetComponent<RiftController>();

            if (controller == null)
            {
                instance.SetActive(false);

                Destroy(instance);

                Debug.LogError(
                    $"RiftController missing on " +
                    $"{definition.riftPrefab.name}"
                );

                return false;
            }

            controller.OnRiftClosed +=
                HandleRiftClosed;

            activeRifts.Add(controller);

            riftRadii.Add(controller, radius);

            controller.Initialize(definition);

            spawnedRiftCount++;

            OnActiveRiftCountChanged?.Invoke(
                ActiveRiftCount
            );

            OnRiftSpawned?.Invoke(controller);

            if (showDebugLogs)
            {
                Debug.Log(
                    $"Rift spawned: {definition.riftName}. " +
                    $"Progress: {spawnedRiftCount}/" +
                    $"{plannedRiftCount}"
                );
            }

            return true;
        }

        return false;
    }

    private bool IsPositionAvailable(
        Vector3 position,
        float radius)
    {
        foreach (RiftController rift in activeRifts)
        {
            if (rift == null)
                continue;

            if (!riftRadii.TryGetValue(
                    rift,
                    out float existingRadius))
            {
                continue;
            }

            float minimumDistance =
                radius +
                existingRadius +
                minRiftGap;

            float distance = Vector3.Distance(
                position,
                rift.transform.position
            );

            if (distance < minimumDistance)
                return false;
        }

        return true;
    }

    private void HandleRiftClosed(
        RiftController rift)
    {
        if (rift == null)
            return;

        if (!activeRifts.Remove(rift))
            return;

        rift.OnRiftClosed -= HandleRiftClosed;

        riftRadii.Remove(rift);

        closedRiftCount++;

        if (scoreManager != null)
        {
            scoreManager.RewardRiftClosed(
                rift.Definition
            );
        }

        OnActiveRiftCountChanged?.Invoke(
            ActiveRiftCount
        );

        OnRiftClosed?.Invoke(rift);

        CheckAllRiftsClosed();

        if (showDebugLogs)
        {
            Debug.Log(
                $"Rift closed. " +
                $"Progress: {closedRiftCount}/" +
                $"{plannedRiftCount}"
            );
        }
    }

    private void CheckAllRiftsClosed()
    {
        if (!generationCompleted ||
            generationFailed)
        {
            return;
        }

        if (activeRifts.Count == 0 &&
            closedRiftCount == plannedRiftCount)
        {
            OnAllRiftsClosed?.Invoke();
        }
    }

    private void FailGeneration(string message)
    {
        isSpawning = false;
        generationCompleted = false;
        generationFailed = true;

        spawnCoroutine = null;

        Debug.LogError(
            $"Rift generation failed: {message}"
        );

        OnGenerationFailed?.Invoke(message);
    }

    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);

            spawnCoroutine = null;
        }

        isSpawning = false;
    }

    public void ClearRifts()
    {
        foreach (RiftController rift in activeRifts)
        {
            if (rift == null)
                continue;

            rift.OnRiftClosed -= HandleRiftClosed;

            rift.gameObject.SetActive(false);

            Destroy(rift.gameObject);
        }

        activeRifts.Clear();

        riftRadii.Clear();

        OnActiveRiftCountChanged?.Invoke(0);
    }

    public void ResetStatistics()
    {
        currentLevel = 0;

        plannedRiftCount = 0;
        spawnedRiftCount = 0;
        closedRiftCount = 0;
        failedRiftCount = 0;

        isSpawning = false;
        generationCompleted = false;
        generationFailed = false;
    }

    private void OnDestroy()
    {
        StopSpawning();

        foreach (RiftController rift in activeRifts)
        {
            if (rift != null)
            {
                rift.OnRiftClosed -=
                    HandleRiftClosed;
            }
        }
    }
}