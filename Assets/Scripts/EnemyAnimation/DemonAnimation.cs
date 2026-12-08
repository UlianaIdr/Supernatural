using UnityEngine;

public class DemonAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private EnemyController enemyController;
    [SerializeField] private DemonSpawnAnimation spawnAnimation;

    [SerializeField] private Transform visual;
    [SerializeField] private Transform leftArmPivot;
    [SerializeField] private Transform rightArmPivot;
    [SerializeField] private Transform leftLegPivot;
    [SerializeField] private Transform rightLegPivot;

    [Header("Walk Animation")]
    [SerializeField] private bool enableWalkAnimation = true;

    [SerializeField, Min(0f)]
    private float walkFrequency = 1.2f;

    [SerializeField, Range(0f, 90f)]
    private float armSwingAmplitude = 20f;

    [SerializeField, Range(0f, 90f)]
    private float legSwingAmplitude = 15f;

    [SerializeField, Min(0f)]
    private float bodyBobAmplitude = 0.015f;

    [Header("Idle Animation")]
    [SerializeField] private bool enableIdleAnimation = true;

    [SerializeField, Min(0f)]
    private float idleFrequency = 0.5f;

    [SerializeField, Min(0f)]
    private float idleAmplitude = 0.005f;

    [Header("Attack Animation")]
    [SerializeField] private bool enableAttackAnimation = true;

    [SerializeField, Range(0f, 120f)]
    private float attackArmAngle = 75f;

    [SerializeField, Range(0f, 45f)]
    private float attackBodyLean = 8f;

    [Header("Animation Settings")]
    [SerializeField, Min(0.1f)]
    private float transitionSpeed = 8f;

    [SerializeField] private bool randomStartPhase = true;

    private Quaternion leftArmStartRotation;
    private Quaternion rightArmStartRotation;
    private Quaternion leftLegStartRotation;
    private Quaternion rightLegStartRotation;

    private Quaternion visualStartRotation;
    private Vector3 visualStartPosition;

    private PlayerHealth playerHealth;

    private float walkPhase;
    private float idlePhase;
    private float attackTimer;

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (enemyController == null)
            enemyController = GetComponent<EnemyController>();

        if (spawnAnimation == null)
            spawnAnimation = GetComponent<DemonSpawnAnimation>();

        if (leftArmPivot != null)
            leftArmStartRotation =
                leftArmPivot.localRotation;

        if (rightArmPivot != null)
            rightArmStartRotation =
                rightArmPivot.localRotation;

        if (leftLegPivot != null)
            leftLegStartRotation =
                leftLegPivot.localRotation;

        if (rightLegPivot != null)
            rightLegStartRotation =
                rightLegPivot.localRotation;

        if (visual != null)
        {
            visualStartPosition =
                visual.localPosition;

            visualStartRotation =
                visual.localRotation;
        }

        if (randomStartPhase)
        {
            walkPhase = Random.Range(
                0f, Mathf.PI * 2f
            );

            idlePhase = Random.Range(
                0f, Mathf.PI * 2f
            );
        }
    }

    private void Start()
    {
        playerHealth =
            FindFirstObjectByType<PlayerHealth>();
    }

    private void LateUpdate()
    {
        if (enemyHealth == null ||
            enemyController == null)
            return;

        if (enemyHealth.IsDead ||
            (playerHealth != null && playerHealth.IsDead))
            return;

        if (spawnAnimation != null &&
            spawnAnimation.IsSpawning)
            return;

        if (!enemyController.enabled)
            return;

        switch (enemyController.CurrentState)
        {
            case EnemyState.Chasing:

                attackTimer = 0f;
                UpdateWalkAnimation();

                break;

            case EnemyState.Attacking:

                UpdateAttackAnimation();

                break;

            case EnemyState.Spawning:

                break;

            case EnemyState.Dead:

                break;

            default:

                attackTimer = 0f;
                UpdateIdleAnimation();

                break;
        }
    }

    private void UpdateWalkAnimation()
    {
        if (!enableWalkAnimation)
        {
            UpdateIdleAnimation();
            return;
        }

        walkPhase = Mathf.Repeat(
            walkPhase +
            Time.deltaTime *
            walkFrequency *
            Mathf.PI * 2f,
            Mathf.PI * 2f
        );

        float wave = Mathf.Sin(walkPhase);

        SetLimbRotation(
            leftArmPivot,
            leftArmStartRotation,
            wave * armSwingAmplitude
        );

        SetLimbRotation(
            rightArmPivot,
            rightArmStartRotation,
            -wave * armSwingAmplitude
        );

        SetLimbRotation(
            leftLegPivot,
            leftLegStartRotation,
            -wave * legSwingAmplitude
        );

        SetLimbRotation(
            rightLegPivot,
            rightLegStartRotation,
            wave * legSwingAmplitude
        );

        float bob =
            Mathf.Abs(wave) * bodyBobAmplitude;

        UpdateBody(bob, 0f);
    }

    private void UpdateIdleAnimation()
    {
        idlePhase = Mathf.Repeat(
            idlePhase +
            Time.deltaTime *
            idleFrequency *
            Mathf.PI * 2f,
            Mathf.PI * 2f
        );

        float bob = enableIdleAnimation
            ? Mathf.Sin(idlePhase) * idleAmplitude
            : 0f;

        ResetLimbs();
        UpdateBody(bob, 0f);
    }

    private void UpdateAttackAnimation()
    {
        if (!enableAttackAnimation ||
            enemyHealth.Definition == null)
        {
            UpdateIdleAnimation();
            return;
        }

        float interval = Mathf.Max(
            0.01f,
            enemyHealth.Definition.attackInterval
        );

        attackTimer += Time.deltaTime;

        float cycle = Mathf.Repeat(
            attackTimer,
            interval
        ) / interval;

        float strike = 0f;

        if (cycle >= 0.7f && cycle < 0.9f)
        {
            strike = Mathf.InverseLerp(
                0.7f,
                0.9f,
                cycle
            );
        }
        else if (cycle >= 0.9f)
        {
            strike = Mathf.InverseLerp(
                1f,
                0.9f,
                cycle
            );
        }

        SetLimbRotation(
            leftArmPivot,
            leftArmStartRotation,
            -attackArmAngle * strike
        );

        SetLimbRotation(
            rightArmPivot,
            rightArmStartRotation,
            -attackArmAngle * strike
        );

        SetLimbRotation(
            leftLegPivot,
            leftLegStartRotation,
            0f
        );

        SetLimbRotation(
            rightLegPivot,
            rightLegStartRotation,
            0f
        );

        UpdateBody(
            0f,
            attackBodyLean * strike
        );
    }

    private void ResetLimbs()
    {
        SetLimbRotation(
            leftArmPivot,
            leftArmStartRotation,
            0f
        );

        SetLimbRotation(
            rightArmPivot,
            rightArmStartRotation,
            0f
        );

        SetLimbRotation(
            leftLegPivot,
            leftLegStartRotation,
            0f
        );

        SetLimbRotation(
            rightLegPivot,
            rightLegStartRotation,
            0f
        );
    }

    private void SetLimbRotation(
        Transform limb,
        Quaternion startRotation,
        float angle)
    {
        if (limb == null)
            return;

        Quaternion targetRotation =
            startRotation *
            Quaternion.Euler(angle, 0f, 0f);

        float blend = 1f - Mathf.Exp(
            -transitionSpeed * Time.deltaTime
        );

        limb.localRotation = Quaternion.Slerp(
            limb.localRotation,
            targetRotation,
            blend
        );
    }

    private void UpdateBody(
        float verticalOffset,
        float lean)
    {
        if (visual == null)
            return;

        float blend = 1f - Mathf.Exp(
            -transitionSpeed * Time.deltaTime
        );

        Vector3 targetPosition =
            visualStartPosition +
            Vector3.up * verticalOffset;

        Quaternion targetRotation =
            visualStartRotation *
            Quaternion.Euler(lean, 0f, 0f);

        visual.localPosition = Vector3.Lerp(
            visual.localPosition,
            targetPosition,
            blend
        );

        visual.localRotation = Quaternion.Slerp(
            visual.localRotation,
            targetRotation,
            blend
        );
    }
}