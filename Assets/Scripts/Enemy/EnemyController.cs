using UnityEngine;

public enum EnemyState
{
    Spawning,
    Chasing,
    Attacking,
    Dead
}

[RequireComponent(typeof(EnemyHealth))]
public class EnemyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private Transform player;
    [SerializeField] private SurfaceManager surfaceManager;
    private PlayerHealth playerHealth;

    [Header("Debug")]
    [SerializeField] private EnemyState currentState;
    [SerializeField] private float distanceToPlayer;
    [SerializeField] private float floorHeight;

    public EnemyDefinition Definition =>
        enemyHealth != null ? enemyHealth.Definition : null;

    public EnemyState CurrentState => currentState;
    public Transform Player => player;
    public float DistanceToPlayer => distanceToPlayer;

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();
    }

    private void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        currentState = EnemyState.Spawning;

        if (player == null && Camera.main != null)
            player = Camera.main.transform;

        if (surfaceManager == null)
        {
            surfaceManager =
                FindFirstObjectByType<SurfaceManager>();
        }

        if (player == null || Definition == null)
        {
            Debug.LogError(
                "EnemyController: references are missing."
            );

            enabled = false;
            return;
        }

        if (Definition.movementType ==
            EnemyMovementType.Ground)
        {
            if (!TrySetFloorPosition())
            {
                Debug.LogWarning(
                    "EnemyController: floor not found."
                );

                enabled = false;
                return;
            }
        }

        currentState = EnemyState.Chasing;
    }

    private void Update()
    {
        if (playerHealth != null && playerHealth.IsDead)
        {
            return;
        }
        if (enemyHealth.IsDead)
        {
            currentState = EnemyState.Dead;
            return;
        }

        if (player == null || Definition == null)
            return;

        Vector3 targetPosition = player.position;

        if (Definition.movementType ==
            EnemyMovementType.Ground)
        {
            targetPosition.y = floorHeight;
        }

        Vector3 direction =
            targetPosition - transform.position;

        distanceToPlayer = direction.magnitude;

        RotateTowardsPlayer(direction);

        if (distanceToPlayer <= Definition.attackDistance)
        {
            currentState = EnemyState.Attacking;
            return;
        }

        currentState = EnemyState.Chasing;

        float movementDistance = Mathf.Min(
            Definition.moveSpeed * Time.deltaTime,
            Mathf.Max(
                0f,
                distanceToPlayer - Definition.attackDistance
            )
        );

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            movementDistance
        );
    }

    private bool TrySetFloorPosition()
    {
        if (surfaceManager == null)
            return false;

        var floors =
            surfaceManager.GetSurfaces(SurfaceType.Floor);

        if (floors.Count == 0)
            return false;

        float closestDistance = float.MaxValue;
        bool floorFound = false;

        foreach (var floor in floors)
        {
            if (floor == null)
                continue;

            float distance = Mathf.Abs(
                transform.position.y - floor.center.y
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                floorHeight = floor.center.y;
                floorFound = true;
            }
        }

        if (!floorFound)
            return false;

        Vector3 position = transform.position;
        position.y = floorHeight;
        transform.position = position;

        return true;
    }

    private void RotateTowardsPlayer(Vector3 direction)
    {
        if (Definition.movementType ==
            EnemyMovementType.Ground)
        {
            direction.y = 0f;
        }

        if (direction.sqrMagnitude < 0.0001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            Definition.rotationSpeed * 90f * Time.deltaTime
        );
    }
}