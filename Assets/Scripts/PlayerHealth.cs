using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField, Min(1f)] private float maxHealth = 100f;

    [Header("Debug")]
    [SerializeField] private float currentHealth;
    [SerializeField] private float lastDamage;
    [SerializeField] private bool isDead;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    public float HealthPercentage =>
        maxHealth > 0f ? currentHealth / maxHealth : 0f;

    public event Action<PlayerHealth> OnHealthChanged;
    public event Action<float> OnDamageTaken;
    public event Action OnPlayerDied;

    private void Awake()
    {
        ResetHealth();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        lastDamage = Mathf.Min(damage, currentHealth);

        currentHealth = Mathf.Max(
            0f,
            currentHealth - damage
        );

        isDead = currentHealth <= 0f;

        OnDamageTaken?.Invoke(lastDamage);
        OnHealthChanged?.Invoke(this);

        Debug.Log(
            "Player HP: " + currentHealth +
            " / " + maxHealth
        );

        if (isDead)
        {
            Debug.Log("Player died.");
            OnPlayerDied?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth = Mathf.Min(
            maxHealth,
            currentHealth + amount
        );

        OnHealthChanged?.Invoke(this);
    }

    public void ResetHealth()
    {
        maxHealth = Mathf.Max(1f, maxHealth);
        currentHealth = maxHealth;
        lastDamage = 0f;
        isDead = false;

        OnHealthChanged?.Invoke(this);
    }
    public void RestoreSavedHealth(float savedHealth)
    {
        currentHealth = Mathf.Clamp(
            savedHealth,
            0f,
            maxHealth
        );

        isDead = currentHealth <= 0f;

        OnHealthChanged?.Invoke(this);
    }
}