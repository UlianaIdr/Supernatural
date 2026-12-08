using UnityEngine;

public class WeaponProjectile : MonoBehaviour
{
    [Header("Collision Settings")]
    [SerializeField, Min(0.001f)]
    private float collisionRadius = 0.02f;

    [Header("Debug")]
    [SerializeField] private WeaponType weaponType;
    [SerializeField] private float baseDamage;
    [SerializeField] private float speed;
    [SerializeField] private float maxDistance;
    [SerializeField] private float travelledDistance;
    [SerializeField] private bool initialized;

    private Vector3 direction;
    private LayerMask enemyLayer;
    private GameObject hitEffect;

    public void Initialize(
        WeaponDefinition definition,
        Vector3 shootDirection,
        LayerMask targetLayer)
    {
        if (definition == null ||
            shootDirection.sqrMagnitude < 0.0001f)
        {
            Destroy(gameObject);
            return;
        }

        weaponType = definition.weaponType;
        baseDamage = definition.baseDamage;
        speed = Mathf.Max(0.1f, definition.projectileSpeed);
        maxDistance = Mathf.Max(0.1f, definition.attackRange);

        direction = shootDirection.normalized;
        enemyLayer = targetLayer;
        hitEffect = definition.hitEffect;

        travelledDistance = 0f;
        initialized = true;
    }

    private void Update()
    {
        if (!initialized)
            return;

        float remainingDistance =
            maxDistance - travelledDistance;

        if (remainingDistance <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        float moveDistance = Mathf.Min(
            speed * Time.deltaTime,
            remainingDistance
        );

        Collider[] overlappingEnemies =
            Physics.OverlapSphere(
                transform.position,
                collisionRadius,
                enemyLayer,
                QueryTriggerInteraction.Collide
            );

        foreach (Collider enemyCollider
                 in overlappingEnemies)
        {
            if (TryHitEnemy(
                enemyCollider,
                transform.position))
            {
                return;
            }
        }

        if (Physics.SphereCast(
            transform.position,
            collisionRadius,
            direction,
            out RaycastHit hit,
            moveDistance,
            enemyLayer,
            QueryTriggerInteraction.Collide))
        {
            if (TryHitEnemy(hit.collider, hit.point))
                return;
        }

        transform.position += direction * moveDistance;

        travelledDistance += moveDistance;

        if (travelledDistance >= maxDistance)
        {
            Destroy(gameObject);
        }
    }

    private bool TryHitEnemy(
        Collider target,
        Vector3 hitPosition)
    {
        EnemyHealth enemyHealth =
            target.GetComponentInParent<EnemyHealth>();

        if (enemyHealth == null || enemyHealth.IsDead)
            return false;

        enemyHealth.TakeDamage(baseDamage, weaponType);

        if (hitEffect != null)
        {
            Instantiate(
                hitEffect,
                hitPosition,
                Quaternion.identity
            );
        }

        initialized = false;
        Destroy(gameObject);

        return true;
    }
}