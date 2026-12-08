using UnityEngine;
using System;
using System.Collections.Generic;

public enum RiftState
{
    Opening,
    Active,
    Closing,
    Closed
}

public class RiftController : MonoBehaviour
{
    [Header("Rift Settings")]
    [SerializeField] private RiftDefinition definition;

    [Header("Animation Settings")]
    [SerializeField] private float openingDuration = 1f;
    [SerializeField] private float closingAnimationDuration = 0.5f;

    [Header("Enemy Spawn")]
    [SerializeField] private Transform enemySpawnPoint;

    [Header("Debug")]
    [SerializeField] private RiftState currentState;
    [SerializeField] private float closingProgress;
    [SerializeField] private int activeEnemyCount;

    private float stateTimer;
    private float enemySpawnTimer;
    private Vector3 originalScale;
    private bool initialized;

    private List<GameObject> activeEnemies = new();

    public RiftDefinition Definition => definition;
    public RiftState CurrentState => currentState;
    public float ClosingProgress => closingProgress;

    public event Action<RiftController> OnRiftClosed;

    public void Initialize(RiftDefinition riftDefinition)
    {
        if (riftDefinition == null)
            return;

        definition = riftDefinition;
        originalScale = transform.localScale;

        transform.localScale = Vector3.zero;

        currentState = RiftState.Opening;
        stateTimer = 0f;
        closingProgress = 0f;
        enemySpawnTimer = 0f;

        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
            return;

        activeEnemies.RemoveAll(enemy => enemy == null);
        activeEnemyCount = activeEnemies.Count;

        switch (currentState)
        {
            case RiftState.Opening:
                UpdateOpening();
                break;

            case RiftState.Active:
                UpdateActive();
                break;

            case RiftState.Closing:
                UpdateClosing();
                break;

            case RiftState.Closed:
                UpdateClosed();
                break;
        }
    }

    private void UpdateOpening()
    {
        stateTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(
            stateTimer / Mathf.Max(0.01f, openingDuration)
        );

        transform.localScale = Vector3.Lerp(
            Vector3.zero,
            originalScale,
            progress
        );

        if (progress >= 1f)
        {
            currentState = RiftState.Active;
            stateTimer = 0f;
        }
    }

    private void UpdateActive()
    {
        if (definition.enemyPrefab == null)
            return;

        enemySpawnTimer += Time.deltaTime;

        if (enemySpawnTimer >= definition.enemySpawnInterval &&
            activeEnemies.Count < definition.maxActiveEnemies)
        {
            SpawnEnemy();
            enemySpawnTimer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        Vector3 spawnPosition = enemySpawnPoint != null
            ? enemySpawnPoint.position
            : transform.position + transform.up * 0.2f;

        GameObject enemy = Instantiate(
            definition.enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        activeEnemies.Add(enemy);
    }

    public void StartClosing()
    {
        if (currentState != RiftState.Active)
            return;

        currentState = RiftState.Closing;
        closingProgress = 0f;
    }

    public void CancelClosing()
    {
        if (currentState != RiftState.Closing)
            return;

        currentState = RiftState.Active;
        closingProgress = 0f;
    }

    private void UpdateClosing()
    {
        closingProgress += Time.deltaTime /
            Mathf.Max(0.01f, definition.closingTime);

        closingProgress = Mathf.Clamp01(closingProgress);

        if (closingProgress >= 1f)
        {
            currentState = RiftState.Closed;
            stateTimer = 0f;

            OnRiftClosed?.Invoke(this);
        }
    }

    private void UpdateClosed()
    {
        stateTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(
            stateTimer /
            Mathf.Max(0.01f, closingAnimationDuration)
        );

        transform.localScale = Vector3.Lerp(
            originalScale,
            Vector3.zero,
            progress
        );

        if (progress >= 1f)
            Destroy(gameObject);
    }
}