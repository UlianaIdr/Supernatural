using UnityEngine;

public class FlyingBatAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private Transform visual;
    [SerializeField] private Transform leftWingPivot;
    [SerializeField] private Transform rightWingPivot;

    [Header("Wing Animation")]
    [SerializeField] private bool enableWingAnimation = true;

    [SerializeField, Min(0f)]
    private float flapFrequency = 3f;

    [SerializeField, Range(0f, 90f)]
    private float flapAmplitude = 40f;

    [Header("Hover Animation")]
    [SerializeField] private bool enableHoverAnimation = true;

    [SerializeField, Min(0f)]
    private float hoverFrequency = 0.8f;

    [SerializeField, Min(0f)]
    private float hoverAmplitude = 0.03f;

    [Header("Animation Settings")]
    [SerializeField] private bool randomStartPhase = true;

    private Quaternion leftWingStartRotation;
    private Quaternion rightWingStartRotation;

    private Vector3 visualStartPosition;

    private float wingPhase;
    private float hoverPhase;

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (leftWingPivot != null)
        {
            leftWingStartRotation =
                leftWingPivot.localRotation;
        }

        if (rightWingPivot != null)
        {
            rightWingStartRotation =
                rightWingPivot.localRotation;
        }

        if (visual != null)
        {
            visualStartPosition =
                visual.localPosition;
        }

        if (randomStartPhase)
        {
            wingPhase = Random.Range(0f, Mathf.PI * 2f);
            hoverPhase = Random.Range(0f, Mathf.PI * 2f);
        }
    }

    private void LateUpdate()
    {
        if (enemyHealth != null && enemyHealth.IsDead)
            return;

        UpdateWings();
        UpdateHover();
    }

    private void UpdateWings()
    {
        wingPhase = Mathf.Repeat(
            wingPhase +
            Time.deltaTime * flapFrequency * Mathf.PI * 2f,
            Mathf.PI * 2f
        );

        float angle = enableWingAnimation
            ? Mathf.Sin(wingPhase) * flapAmplitude
            : 0f;

        if (leftWingPivot != null)
        {
            leftWingPivot.localRotation =
                leftWingStartRotation *
                Quaternion.Euler(0f, 0f, -angle);
        }

        if (rightWingPivot != null)
        {
            rightWingPivot.localRotation =
                rightWingStartRotation *
                Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void UpdateHover()
    {
        if (visual == null)
            return;

        hoverPhase = Mathf.Repeat(
            hoverPhase +
            Time.deltaTime * hoverFrequency * Mathf.PI * 2f,
            Mathf.PI * 2f
        );

        float offset = enableHoverAnimation
            ? Mathf.Sin(hoverPhase) * hoverAmplitude
            : 0f;

        visual.localPosition =
            visualStartPosition +
            Vector3.up * offset;
    }
}