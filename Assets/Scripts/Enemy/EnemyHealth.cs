using UnityEngine;
using System;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private EnemyDefinition definition;

    [Header("Death Settings")]
    [SerializeField] private float deathDelay = 0.3f;

    [Header("Debug")]
    [SerializeField] private float maxHealth;
    [SerializeField] private float currentHealth;
    [SerializeField] private float lastDamage;
    [SerializeField] private float lastDamageMultiplier;
    [SerializeField] private bool isDead;

    public EnemyDefinition Definition => definition;
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    public float HealthPercentage =>
        maxHealth > 0f ? currentHealth / maxHealth : 0f;

    public event Action<EnemyHealth, float> OnDamageTaken;
    public event Action<EnemyHealth> OnHealthChanged;
    public event Action<EnemyHealth> OnEnemyDied;

    private void Awake()
    {
        if (definition == null)
        {
            Debug.LogError(
                "EnemyDefinition is missing on " + gameObject.name
            );

            enabled = false;
            return;
        }

        maxHealth = Mathf.Max(1f, definition.maxHealth);
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(
        float baseDamage,
        WeaponType weaponType)
    {
        if (isDead || definition == null || baseDamage <= 0f)
            return;

        lastDamageMultiplier =
            definition.GetDamageMultiplier(weaponType);

        lastDamage = baseDamage * lastDamageMultiplier;

        if (lastDamage <= 0f)
        {
            Debug.Log(
                definition.enemyName +
                " is immune to " + weaponType
            );

            return;
        }

        currentHealth = Mathf.Max(
            0f,
            currentHealth - lastDamage
        );

        OnDamageTaken?.Invoke(this, lastDamage);
        OnHealthChanged?.Invoke(this);

        Debug.Log(
            definition.enemyName +
            " | Damage: " + lastDamage +
            " | HP: " + currentHealth +
            " / " + maxHealth
        );

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || definition == null || amount <= 0f)
            return;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );

        OnHealthChanged?.Invoke(this);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentHealth = 0f;

        foreach (Collider enemyCollider
                 in GetComponentsInChildren<Collider>())
        {
            enemyCollider.enabled = false;
        }

        Debug.Log(definition.enemyName + " died.");

        OnEnemyDied?.Invoke(this);

        Destroy(gameObject, deathDelay);
    }
}