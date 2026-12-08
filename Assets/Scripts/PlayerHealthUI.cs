using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private Image fillImage;
    [SerializeField] private Transform playerCamera;

    [Header("UI Settings")]
    [SerializeField] private bool facePlayer = true;

    [Header("Health Colors")]
    [SerializeField] private Color highHealthColor = Color.green;
    [SerializeField] private Color mediumHealthColor = Color.yellow;
    [SerializeField] private Color lowHealthColor = Color.red;

    [Header("Color Thresholds")]
    [SerializeField, Range(0f, 1f)]
    private float mediumHealthThreshold = 0.5f;

    [SerializeField, Range(0f, 1f)]
    private float lowHealthThreshold = 0.25f;

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHealthUI;
            UpdateHealthUI(playerHealth);
        }
    }

    private void Start()
    {
        if (playerHealth != null)
            UpdateHealthUI(playerHealth);
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthUI;
        }
    }

    private void LateUpdate()
    {
        if (!facePlayer || playerCamera == null)
            return;

        Vector3 direction =
            transform.position - playerCamera.position;

        if (direction.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(
                direction,
                playerCamera.up
            );
        }
    }

    private void UpdateHealthUI(PlayerHealth health)
    {
        float percentage = Mathf.Clamp01(
            health.HealthPercentage
        );

        if (healthSlider != null)
        {
            healthSlider.value = percentage;
        }

        if (healthText != null)
        {
            healthText.text = "HP: " +
                Mathf.CeilToInt(health.CurrentHealth) +
                " / " +
                Mathf.CeilToInt(health.MaxHealth);
        }

        if (fillImage != null)
        {
            if (percentage <= lowHealthThreshold)
            {
                fillImage.color = lowHealthColor;
            }
            else if (percentage <= mediumHealthThreshold)
            {
                fillImage.color = mediumHealthColor;
            }
            else
            {
                fillImage.color = highHealthColor;
            }
        }
    }
}