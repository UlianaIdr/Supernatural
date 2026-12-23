using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class RiftSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SurfaceManager surfaceManager;
    [SerializeField] private RiftPositionGenerator positionGenerator;

    [Header("Standalone Testing")]
    [SerializeField] private bool autoStart;
    [SerializeField] private LevelDefinition testLevel;

    [Header("Placement Settings")]
    [SerializeField, Min(0f)] private float minRiftGap = 0.3f;
    [SerializeField, Min(1)] private int maxSpawnAttempts = 50;
    [SerializeField, Min(1f)] private float surfaceWaitTimeout = 30f;

    [Header("Generation Settings")]
    [SerializeField, Min(1)] private int generationRetries = 3;
    [SerializeField, Min(0f)] private float retryDelay = 0.5f;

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
    [SerializeField] private List<RiftController> activeRifts = new();

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs;

    private readonly Dictionary<RiftController, float> riftRadii = new();
    private Coroutine spawnCoroutine;

    public int CurrentLevel => currentLevel;
    public int PlannedRiftCount => plannedRiftCount;
    public int SpawnedRiftCount => spawnedRiftCount;
    public int ClosedRiftCount => closedRiftCount;
    public int FailedRiftCount => failedRiftCount;
    public int ActiveRiftCount => activeRifts.Count;
    public bool IsSpawning => isSpawning;
    public bool GenerationCompleted => generationCompleted;
    public bool GenerationFailed => generationFailed;

    public LevelDefinition CurrentDefinition { get; private set; }

    public event Action<RiftController> OnRiftSpawned;
    public event Action<RiftController> OnRiftClosed;
    public event Action<int> OnActiveRiftCountChanged;
    public event Action OnGenerationCompleted;
    public event Action OnAllRiftsClosed;
    public event Action<string> OnGenerationFailed;

    private void Awake()
    {
        if (surfaceManager == null)
            surfaceManager = FindFirstObjectByType<SurfaceManager>();
        if (positionGenerator == null)
            positionGenerator = FindFirstObjectByType<RiftPositionGenerator>();
    }

    private void Start()
    {
        if (autoStart && testLevel != null)
            StartLevel(testLevel);
    }

    public void StartLevel(LevelDefinition definition)
    {
        StopSpawning();
        ClearRifts();
        ResetStatistics();
        CurrentDefinition = definition;

        if (definition == null)
        {
            FailGeneration("Level definition is missing.");
            return;
        }

        currentLevel = definition.levelNumber;
        plannedRiftCount = definition.riftCount;
        if (surfaceManager == null || positionGenerator == null)
        {
            FailGeneration("Required surface references are missing.");
            return;
        }

        var plan = BuildSpawnPlan(definition);
        if (plan == null)
        {
            FailGeneration("Unable to create a valid rift spawn plan.");
            return;
        }

        isSpawning = true;
        spawnCoroutine = StartCoroutine(SpawnLevelRifts(plan));
    }

    private static List<RiftDefinition> BuildSpawnPlan(LevelDefinition level)
    {
        if (level.availableRifts == null || level.riftCount <= 0)
            return null;

        var available = new List<RiftDefinition>();
        var types = new HashSet<RiftType>();
        foreach (var rift in level.availableRifts)
        {
            if (rift == null || rift.riftPrefab == null || rift.enemyPrefab == null)
                return null;
            if (types.Add(rift.riftType))
                available.Add(rift);
        }

        if (available.Count == 0 || (level.guaranteeAllRiftTypes && level.riftCount < available.Count))
            return null;

        var plan = new List<RiftDefinition>(level.riftCount);
        if (level.guaranteeAllRiftTypes)
        {
            // Shuffle only the required prefix. Extra slots can repeat any type.
            plan.AddRange(available);
            for (int i = plan.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (plan[i], plan[j]) = (plan[j], plan[i]);
            }
        }

        while (plan.Count < level.riftCount)
            plan.Add(available[Random.Range(0, available.Count)]);

        return plan;
    }

    private IEnumerator SpawnLevelRifts(List<RiftDefinition> plan)
    {
        yield return null;

        float waitTime = 0f;
        while (!surfaceManager.IsReady)
        {
            waitTime += Time.unscaledDeltaTime;
            if (waitTime >= surfaceWaitTimeout)
            {
                FailGeneration("Room surface detection timed out.");
                yield break;
            }
            yield return null;
        }

        if (showDebugLogs)
            Debug.Log($"Starting level {currentLevel}. Planned rifts: {plan.Count}");

        for (int i = 0; i < plan.Count; i++)
        {
            if (i > 0)
                yield return new WaitForSeconds(CurrentDefinition.riftSpawnDelay);

            bool spawned = false;
            for (int retry = 0; retry < generationRetries; retry++)
            {
                if (retry > 0)
                    yield return new WaitForSeconds(retryDelay);
                if (TrySpawnRift(plan[i]))
                {
                    spawned = true;
                    break;
                }
            }

            if (!spawned)
            {
                failedRiftCount++;
                FailGeneration($"Unable to place rift: {plan[i].riftName}");
                yield break;
            }
        }

        FinishGeneration(true);
        OnGenerationCompleted?.Invoke();
        CheckAllRiftsClosed();

        if (showDebugLogs)
            Debug.Log($"Level {currentLevel} generation completed. Spawned: {spawnedRiftCount}");
    }

    private bool TrySpawnRift(RiftDefinition definition)
    {
        float radius = definition.riftSize.magnitude * 0.5f;
        for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
        {
            if (!positionGenerator.TryGeneratePosition(definition.surfaceType, definition.riftSize,
                    out var position, out var rotation) || !IsPositionAvailable(position, radius))
                continue;

            var instance = Instantiate(definition.riftPrefab, position, rotation);
            if (!instance.TryGetComponent<RiftController>(out var controller))
            {
                instance.SetActive(false);
                Destroy(instance);
                Debug.LogError($"RiftController missing on {definition.riftPrefab.name}");
                return false;
            }

            controller.OnRiftClosed += HandleRiftClosed;
            activeRifts.Add(controller);
            riftRadii.Add(controller, radius);
            controller.Initialize(definition);
            spawnedRiftCount++;

            OnActiveRiftCountChanged?.Invoke(ActiveRiftCount);
            OnRiftSpawned?.Invoke(controller);
            if (showDebugLogs)
                Debug.Log($"Rift spawned: {definition.riftName}. Progress: {spawnedRiftCount}/{plannedRiftCount}");
            return true;
        }

        return false;
    }

    private bool IsPositionAvailable(Vector3 position, float radius)
    {
        foreach (var rift in activeRifts)
        {
            if (rift == null || !riftRadii.TryGetValue(rift, out float existingRadius))
                continue;

            if (Vector3.Distance(position, rift.transform.position) < radius + existingRadius + minRiftGap)
                return false;
        }
        return true;
    }

    private void HandleRiftClosed(RiftController rift)
    {
        if (rift == null || !activeRifts.Remove(rift))
            return;

        rift.OnRiftClosed -= HandleRiftClosed;
        riftRadii.Remove(rift);
        closedRiftCount++;

        OnActiveRiftCountChanged?.Invoke(ActiveRiftCount);
        OnRiftClosed?.Invoke(rift);
        CheckAllRiftsClosed();
        if (showDebugLogs)
            Debug.Log($"Rift closed. Progress: {closedRiftCount}/{plannedRiftCount}");
    }

    private void CheckAllRiftsClosed()
    {
        if (generationCompleted && !generationFailed &&
            ActiveRiftCount == 0 && closedRiftCount == plannedRiftCount)
            OnAllRiftsClosed?.Invoke();
    }

    private void FinishGeneration(bool success)
    {
        isSpawning = false;
        generationCompleted = success;
        generationFailed = !success;
        spawnCoroutine = null;
    }

    private void FailGeneration(string message)
    {
        FinishGeneration(false);
        Debug.LogError($"Rift generation failed: {message}");
        OnGenerationFailed?.Invoke(message);
    }

    public void StopSpawning()
    {
        if (spawnCoroutine != null)
            StopCoroutine(spawnCoroutine);

        spawnCoroutine = null;
        isSpawning = false;
    }

    public void ClearRifts()
    {
        foreach (var rift in activeRifts)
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
        plannedRiftCount = spawnedRiftCount = closedRiftCount = failedRiftCount = 0;
        isSpawning = generationCompleted = generationFailed = false;
    }

    private void OnDestroy()
    {
        StopSpawning();
        foreach (var rift in activeRifts)
        {
            if (rift != null)
                rift.OnRiftClosed -= HandleRiftClosed;
        }
    }
}
