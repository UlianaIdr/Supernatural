using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[DefaultExecutionOrder(-100)]
public class DemonSpawnAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private EnemyAttack enemyAttack;
    [SerializeField] private Transform visual;
    [SerializeField] private BoxCollider bodyCollider;

    [Header("Spawn Settings")]
    [SerializeField, Min(0.01f)]
    private float spawnDuration = 1f;

    [SerializeField, Min(0f)]
    private float floorOffset = 0f;

    [SerializeField, Range(0.01f, 1f)]
    private float initialScale = 0.1f;

    [Header("Animation Curve")]
    [SerializeField]
    private AnimationCurve spawnCurve =
        AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Debug")]
    [SerializeField] private bool isSpawning;
    [SerializeField] private float floorHeight;
    [SerializeField] private float spawnProgress;

    private Vector3 originalVisualScale;
    private PlayerHealth playerHealth;

    public bool IsSpawning => isSpawning;

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (enemyController == null)
            enemyController = GetComponent<EnemyController>();

        if (enemyAttack == null)
            enemyAttack = GetComponent<EnemyAttack>();

        if (bodyCollider == null)
            bodyCollider = GetComponent<BoxCollider>();

        if (visual != null)
            originalVisualScale = visual.localScale;

        SetGameplayEnabled(false);

        isSpawning = true;

        if (visual != null)
        {
            visual.localScale =
                originalVisualScale * initialScale;
        }
    }

    private IEnumerator Start()
    {
        playerHealth =
            FindFirstObjectByType<PlayerHealth>();

        Vector3 startPosition = transform.position;

        floorHeight = FindFloorHeight();

        Vector3 targetPosition = new Vector3(
            startPosition.x,
            floorHeight + floorOffset,
            startPosition.z
        );

        float elapsed = 0f;

        while (elapsed < spawnDuration)
        {
            if ((enemyHealth != null &&
                 enemyHealth.IsDead) ||
                (playerHealth != null &&
                 playerHealth.IsDead))
            {
                Destroy(gameObject);
                yield break;
            }

            elapsed += Time.deltaTime;

            spawnProgress = Mathf.Clamp01(
                elapsed / spawnDuration
            );

            float progress = Mathf.Clamp01(
                spawnCurve.Evaluate(spawnProgress)
            );

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            if (visual != null)
            {
                float scale = Mathf.Lerp(
                    initialScale,
                    1f,
                    progress
                );

                visual.localScale =
                    originalVisualScale * scale;
            }

            yield return null;
        }

        transform.position = targetPosition;

        if (visual != null)
            visual.localScale = originalVisualScale;

        spawnProgress = 1f;
        isSpawning = false;

        SetGameplayEnabled(true);
    }

    private float FindFloorHeight()
    {
        SurfaceManager surfaceManager =
            FindFirstObjectByType<SurfaceManager>();

        if (surfaceManager == null)
            return transform.position.y;

        var floors = surfaceManager.GetSurfaces(
            SurfaceType.Floor
        );

        float closestHeight = transform.position.y;
        float closestDistance = float.MaxValue;

        foreach (var floor in floors)
        {
            if (floor == null)
                continue;

            float height = floor.center.y;

            float distance = Mathf.Abs(
                transform.position.y - height
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestHeight = height;
            }
        }

        return closestHeight;
    }

    private void SetGameplayEnabled(bool value)
    {
        if (enemyController != null)
            enemyController.enabled = value;

        if (enemyAttack != null)
            enemyAttack.enabled = value;

        if (bodyCollider != null)
            bodyCollider.enabled = value;
    }
}