using UnityEngine;
using System;
using System.Collections.Generic;

public enum ScoreSource
{
    Enemy,
    Rift,
    Level
}

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private EnemyManager enemyManager;

    [Header("Score Statistics")]
    [SerializeField] private int totalScore;
    [SerializeField] private int enemyScore;
    [SerializeField] private int riftScore;
    [SerializeField] private int levelScore;

    [Header("Session Statistics")]
    [SerializeField] private int totalKilledEnemies;
    [SerializeField] private int totalClosedRifts;
    [SerializeField] private int completedLevels;

    [Header("Enemy Statistics")]
    [SerializeField] private int spidersKilled;
    [SerializeField] private int flyingBatsKilled;
    [SerializeField] private int ghostsKilled;
    [SerializeField] private int demonsKilled;

    [Header("Settings")]
    [SerializeField] private bool scoringEnabled = true;
    [SerializeField] private bool showDebugLogs = false;

    private readonly HashSet<int> rewardedLevels = new();

    private bool isSubscribed;

    public int TotalScore => totalScore;
    public int EnemyScore => enemyScore;
    public int RiftScore => riftScore;
    public int LevelScore => levelScore;

    public int TotalKilledEnemies => totalKilledEnemies;
    public int TotalClosedRifts => totalClosedRifts;
    public int CompletedLevels => completedLevels;

    public int SpidersKilled => spidersKilled;
    public int FlyingBatsKilled => flyingBatsKilled;
    public int GhostsKilled => ghostsKilled;
    public int DemonsKilled => demonsKilled;

    public bool ScoringEnabled => scoringEnabled;

    public event Action<int> OnScoreChanged;

    public event Action<int, ScoreSource>
        OnScoreAdded;

    public event Action OnStatisticsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        ResetScore();
    }

    private void OnEnable()
    {
        SubscribeToEnemyManager();
    }

    private void Start()
    {
        SubscribeToEnemyManager();
    }

    private void SubscribeToEnemyManager()
    {
        if (isSubscribed)
            return;

        if (enemyManager == null)
            enemyManager = EnemyManager.Instance;

        if (enemyManager == null)
        {
            enemyManager =
                FindFirstObjectByType<EnemyManager>();
        }

        if (enemyManager == null)
            return;

        enemyManager.OnEnemyKilled += HandleEnemyKilled;

        isSubscribed = true;
    }

    private void HandleEnemyKilled(EnemyHealth enemy)
    {
        if (!scoringEnabled ||
            enemy == null ||
            enemy.Definition == null)
        {
            return;
        }

        EnemyDefinition definition = enemy.Definition;

        totalKilledEnemies++;

        switch (definition.enemyType)
        {
            case EnemyType.Spider:
                spidersKilled++;
                break;

            case EnemyType.FlyingHand:
                flyingBatsKilled++;
                break;

            case EnemyType.Ghost:
                ghostsKilled++;
                break;

            case EnemyType.Demon:
                demonsKilled++;
                break;
        }

        AddScore(
            definition.scoreReward,
            ScoreSource.Enemy
        );
    }

    public void RewardRiftClosed(RiftDefinition definition)
    {
        if (!scoringEnabled || definition == null)
            return;

        totalClosedRifts++;

        AddScore(
            definition.scoreReward,
            ScoreSource.Rift
        );
    }

    public void RewardLevelCompleted(LevelDefinition definition)
    {
        if (!scoringEnabled || definition == null)
            return;

        if (!rewardedLevels.Add(definition.levelNumber))
            return;

        completedLevels++;

        AddScore(
            definition.completionScore,
            ScoreSource.Level
        );
    }

    private void AddScore(
        int amount,
        ScoreSource source)
    {
        if (!scoringEnabled)
            return;

        amount = Mathf.Max(0, amount);

        totalScore += amount;

        switch (source)
        {
            case ScoreSource.Enemy:
                enemyScore += amount;
                break;

            case ScoreSource.Rift:
                riftScore += amount;
                break;

            case ScoreSource.Level:
                levelScore += amount;
                break;
        }

        OnScoreChanged?.Invoke(totalScore);

        if (amount > 0)
        {
            OnScoreAdded?.Invoke(amount, source);
        }

        OnStatisticsChanged?.Invoke();

        if (showDebugLogs)
        {
            Debug.Log(
                $"Score added: +{amount} | " +
                $"Source: {source} | " +
                $"Total: {totalScore}"
            );
        }
    }

    public void SetScoringEnabled(bool value)
    {
        scoringEnabled = value;
    }

    public void ResetScore()
    {
        totalScore = 0;
        enemyScore = 0;
        riftScore = 0;
        levelScore = 0;

        totalKilledEnemies = 0;
        totalClosedRifts = 0;
        completedLevels = 0;

        spidersKilled = 0;
        flyingBatsKilled = 0;
        ghostsKilled = 0;
        demonsKilled = 0;

        rewardedLevels.Clear();

        OnScoreChanged?.Invoke(totalScore);
        OnStatisticsChanged?.Invoke();

        if (showDebugLogs)
            Debug.Log("Score statistics reset.");
    }

    private void OnDisable()
    {
        if (enemyManager != null && isSubscribed)
        {
            enemyManager.OnEnemyKilled -=
                HandleEnemyKilled;
        }

        isSubscribed = false;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
    public void WriteSaveData(GameSaveData data)
    {
        if (data == null)
            return;

        data.totalScore = totalScore;

        data.enemyScore = enemyScore;
        data.riftScore = riftScore;
        data.levelScore = levelScore;

        data.totalKilledEnemies =
            totalKilledEnemies;

        data.totalClosedRifts =
            totalClosedRifts;

        data.completedLevels =
            completedLevels;

        data.spidersKilled =
            spidersKilled;

        data.flyingBatsKilled =
            flyingBatsKilled;

        data.ghostsKilled =
            ghostsKilled;

        data.demonsKilled =
            demonsKilled;
    }
    public void RestoreSaveData(GameSaveData data)
    {
        if (data == null)
            return;

        totalScore = data.totalScore;

        enemyScore = data.enemyScore;
        riftScore = data.riftScore;
        levelScore = data.levelScore;

        totalKilledEnemies =
            data.totalKilledEnemies;

        totalClosedRifts =
            data.totalClosedRifts;

        completedLevels =
            data.completedLevels;

        spidersKilled =
            data.spidersKilled;

        flyingBatsKilled =
            data.flyingBatsKilled;

        ghostsKilled =
            data.ghostsKilled;

        demonsKilled =
            data.demonsKilled;

        rewardedLevels.Clear();

        for (int level = 1;
             level <= data.lastCompletedLevel;
             level++)
        {
            rewardedLevels.Add(level);
        }

        OnScoreChanged?.Invoke(totalScore);

        OnStatisticsChanged?.Invoke();

        if (showDebugLogs)
        {
            Debug.Log(
                $"Score restored: {totalScore}"
            );
        }
    }
}