using UnityEngine;
using System;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [Header("Statistics")]
    [SerializeField] private int activeEnemyCount;
    [SerializeField] private int totalSpawnedEnemies;
    [SerializeField] private int totalKilledEnemies;

    [Header("Active Enemies")]
    [SerializeField]
    private List<EnemyHealth> activeEnemies = new();

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs = false;

    public int ActiveEnemyCount => activeEnemyCount;
    public int TotalSpawnedEnemies => totalSpawnedEnemies;
    public int TotalKilledEnemies => totalKilledEnemies;

    public bool HasActiveEnemies => activeEnemyCount > 0;

    public event Action<EnemyHealth> OnEnemyRegistered;
    public event Action<EnemyHealth> OnEnemyKilled;
    public event Action<int> OnEnemyCountChanged;
    public event Action OnAllEnemiesDefeated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        activeEnemies.Clear();

        activeEnemyCount = 0;
        totalSpawnedEnemies = 0;
        totalKilledEnemies = 0;
    }

    private void Update()
    {
        RemoveInvalidEnemies();
    }

    public void RegisterEnemy(EnemyHealth enemy)
    {
        if (enemy == null || enemy.IsDead)
            return;

        if (activeEnemies.Contains(enemy))
            return;

        activeEnemies.Add(enemy);

        enemy.OnEnemyDied += HandleEnemyDeath;

        totalSpawnedEnemies++;

        UpdateEnemyCount();

        OnEnemyRegistered?.Invoke(enemy);

        if (showDebugLogs)
        {
            Debug.Log(
                $"Enemy registered: {enemy.name}. " +
                $"Active enemies: {activeEnemyCount}"
            );
        }
    }

    private void HandleEnemyDeath(EnemyHealth enemy)
    {
        if (enemy == null)
            return;

        if (!activeEnemies.Remove(enemy))
            return;

        enemy.OnEnemyDied -= HandleEnemyDeath;

        totalKilledEnemies++;

        OnEnemyKilled?.Invoke(enemy);

        UpdateEnemyCount();

        if (showDebugLogs)
        {
            Debug.Log(
                $"Enemy killed: {enemy.name}. " +
                $"Total killed: {totalKilledEnemies}"
            );
        }
    }

    private void UpdateEnemyCount()
    {
        int previousCount = activeEnemyCount;

        activeEnemyCount = activeEnemies.Count;

        if (previousCount != activeEnemyCount)
        {
            OnEnemyCountChanged?.Invoke(
                activeEnemyCount
            );
        }

        if (previousCount > 0 &&
            activeEnemyCount == 0)
        {
            OnAllEnemiesDefeated?.Invoke();
        }
    }

    private void RemoveInvalidEnemies()
    {
        bool changed = false;

        for (int i = activeEnemies.Count - 1;
             i >= 0;
             i--)
        {
            EnemyHealth enemy = activeEnemies[i];

            if (enemy == null)
            {
                activeEnemies.RemoveAt(i);

                changed = true;
            }
        }

        if (changed)
            UpdateEnemyCount();
    }

    public int GetEnemyCount(EnemyType enemyType)
    {
        int count = 0;

        foreach (EnemyHealth enemy in activeEnemies)
        {
            if (enemy == null ||
                enemy.IsDead ||
                enemy.Definition == null)
            {
                continue;
            }

            if (enemy.Definition.enemyType == enemyType)
                count++;
        }

        return count;
    }

    public void ClearAllEnemies()
    {
        foreach (EnemyHealth enemy in activeEnemies)
        {
            if (enemy == null)
                continue;

            enemy.OnEnemyDied -= HandleEnemyDeath;

            enemy.gameObject.SetActive(false);

            Destroy(enemy.gameObject);
        }

        activeEnemies.Clear();

        activeEnemyCount = 0;

        OnEnemyCountChanged?.Invoke(0);

        if (showDebugLogs)
            Debug.Log("All enemies cleared.");
    }

    public void ResetStatistics()
    {
        totalSpawnedEnemies = 0;
        totalKilledEnemies = 0;

        if (showDebugLogs)
            Debug.Log("Enemy statistics reset.");
    }

    private void OnDestroy()
    {
        foreach (EnemyHealth enemy in activeEnemies)
        {
            if (enemy != null)
                enemy.OnEnemyDied -= HandleEnemyDeath;
        }

        if (Instance == this)
            Instance = null;
    }
}