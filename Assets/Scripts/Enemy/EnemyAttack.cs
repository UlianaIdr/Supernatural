using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyController))]
public class EnemyAttack : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Debug")]
    [SerializeField] private float attackTimer;
    [SerializeField] private bool isAttacking;
    [SerializeField] private int attackCount;

    public float AttackElapsed => attackTimer;
    public int CompletedHits => attackCount;

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (enemyController == null)
            enemyController = GetComponent<EnemyController>();
    }

    private void Start()
    {
        if (playerHealth == null)
        {
            playerHealth =
                FindFirstObjectByType<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            Debug.LogError(
                "EnemyAttack: PlayerHealth not found."
            );

            enabled = false;
        }
    }

    private void Update()
    {
        isAttacking = !enemyHealth.IsDead && playerHealth != null && !playerHealth.IsDead &&
            enemyHealth.Definition != null && enemyController.enabled &&
            enemyController.CurrentState == EnemyState.Attacking;

        if (!isAttacking)
        {
            attackTimer = 0f;
            return;
        }

        attackTimer += Time.deltaTime;

        if (attackTimer >= enemyHealth.Definition.attackInterval)
        {
            AttackPlayer();
            attackTimer = 0f;
        }
    }

    private void AttackPlayer()
    {
        float damage =
            enemyHealth.Definition.attackDamage;

        playerHealth.TakeDamage(damage);

        attackCount++;

        Debug.Log(
            enemyHealth.Definition.enemyName +
            " attacked player. Damage: " + damage
        );
    }
}