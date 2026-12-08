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

    private void Start()
    {
        Register();
    }

    private void Update()
    {
        if (!isRegistered)
            Register();
    }

    private void Register()
    {
        if (isRegistered)
            return;

        if (enemyHealth == null || enemyHealth.IsDead)
            return;

        if (EnemyManager.Instance == null)
            return;

        EnemyManager.Instance.RegisterEnemy(enemyHealth);

        isRegistered = true;
    }
}