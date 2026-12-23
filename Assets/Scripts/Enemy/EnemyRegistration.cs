using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
public class EnemyRegistration : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;

    private bool isRegistered;

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();
    }

    private void Start() => TryRegister();

    private void Update()
    {
        if (!isRegistered)
            TryRegister();
    }

    private void TryRegister()
    {
        var manager = EnemyManager.Instance;
        if (manager == null || enemyHealth == null || enemyHealth.IsDead)
            return;

        manager.RegisterEnemy(enemyHealth);
        isRegistered = true;
    }
}