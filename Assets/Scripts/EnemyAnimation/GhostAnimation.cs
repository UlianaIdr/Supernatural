using UnityEngine;
using System.Collections.Generic;

public class GhostAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private EnemyController enemyController;

    [SerializeField] private Transform visual;
    [SerializeField] private Transform leftArmPivot;
    [SerializeField] private Transform rightArmPivot;
    [SerializeField] private Transform tailPivot;

    [Header("Hover Animation")]
    [SerializeField] private bool enableHover = true;

    [SerializeField, Min(0f)]
    private float hoverFrequency = 0.6f;

    [SerializeField, Min(0f)]
    private float hoverAmplitude = 0.06f;

    [SerializeField, Range(0f, 45f)]
    private float bodySwayAmplitude = 5f;

    [Header("Arm Animation")]
    [SerializeField] private bool enableArmAnimation = true;

    [SerializeField, Min(0f)]
    private float armSwingFrequency = 0.5f;

    [SerializeField, Range(0f, 90f)]
    private float armSwingAmplitude = 12f;

    [Header("Tail Animation")]
    [SerializeField] private bool enableTailAnimation = true;

    [SerializeField, Min(0f)]
    private float tailSwingFrequency = 0.8f;

    [SerializeField, Range(0f, 90f)]
    private float tailSwingAmplitude = 15f;

    [Header("Opacity Animation")]
    [SerializeField] private bool enableOpacityAnimation = true;

    [SerializeField] private Renderer[] transparentRenderers;

    [SerializeField, Min(0f)]
    private float opacityFrequency = 0.4f;

    [SerializeField, Range(0f, 1f)]
    private float minOpacityMultiplier = 0.6f;

    [SerializeField, Range(0f, 1f)]
    private float maxOpacityMultiplier = 1f;

    [Header("Attack Animation")]
    [SerializeField] private bool enableAttackAnimation = true;

    [SerializeField, Range(0f, 120f)]
    private float attackArmAngle = 65f;

    [Header("Animation Settings")]
    [SerializeField, Min(0.1f)]
    private float transitionSpeed = 8f;

    [SerializeField] private bool randomStartPhase = true;

    private Quaternion visualStartRotation;
    private Quaternion leftArmStartRotation;
    private Quaternion rightArmStartRotation;
    private Quaternion tailStartRotation;

    private Vector3 visualStartPosition;

    private PlayerHealth playerHealth;

    private float hoverPhase;
    private float armPhase;
    private float tailPhase;
    private float opacityPhase;
    private float attackTimer;

    private MaterialPropertyBlock propertyBlock;

    private readonly List<OpacityTarget> opacityTargets = new();

    private static readonly int BaseColorId =
        Shader.PropertyToID("_BaseColor");

    private class OpacityTarget
    {
        public Renderer renderer;
        public int materialIndex;
        public Color originalColor;
    }

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (enemyController == null)
            enemyController = GetComponent<EnemyController>();

        if (visual != null)
        {
            visualStartPosition = visual.localPosition;
            visualStartRotation = visual.localRotation;
        }

        if (leftArmPivot != null)
        {
            leftArmStartRotation =
                leftArmPivot.localRotation;
        }

        if (rightArmPivot != null)
        {
            rightArmStartRotation =
                rightArmPivot.localRotation;
        }

        if (tailPivot != null)
        {
            tailStartRotation =
                tailPivot.localRotation;
        }

        if (randomStartPhase)
        {
            hoverPhase = Random.Range(0f, Mathf.PI * 2f);
            armPhase = Random.Range(0f, Mathf.PI * 2f);
            tailPhase = Random.Range(0f, Mathf.PI * 2f);
            opacityPhase = Random.Range(0f, Mathf.PI * 2f);
        }

        InitializeOpacity();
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
        {
            return;
        }

        if (enemyHealth.IsDead ||
            (playerHealth != null && playerHealth.IsDead))
        {
            return;
        }

        UpdateHover();
        UpdateTail();
        UpdateOpacity();

        if (enemyController.CurrentState ==
            EnemyState.Attacking)
        {
            UpdateAttackAnimation();
        }
        else
        {
            attackTimer = 0f;
            UpdateArmAnimation();
        }
    }

    private float AdvancePhase(
        float phase,
        float frequency)
    {
        return Mathf.Repeat(
            phase +
            Time.deltaTime *
            frequency *
            Mathf.PI * 2f,
            Mathf.PI * 2f
        );
    }

    private void UpdateHover()
    {
        if (visual == null)
            return;

        hoverPhase = AdvancePhase(
            hoverPhase,
            hoverFrequency
        );

        float offset = enableHover
            ? Mathf.Sin(hoverPhase) * hoverAmplitude
            : 0f;

        float sway = enableHover
            ? Mathf.Sin(hoverPhase) * bodySwayAmplitude
            : 0f;

        visual.localPosition =
            visualStartPosition +
            Vector3.up * offset;

        visual.localRotation =
            visualStartRotation *
            Quaternion.Euler(0f, 0f, sway);
    }

    private void UpdateArmAnimation()
    {
        armPhase = AdvancePhase(
            armPhase,
            armSwingFrequency
        );

        float angle = enableArmAnimation
            ? Mathf.Sin(armPhase) * armSwingAmplitude
            : 0f;

        SetRotation(
            leftArmPivot,
            leftArmStartRotation,
            new Vector3(angle, 0f, angle * 0.5f)
        );

        SetRotation(
            rightArmPivot,
            rightArmStartRotation,
            new Vector3(-angle, 0f, -angle * 0.5f)
        );
    }

    private void UpdateTail()
    {
        tailPhase = AdvancePhase(
            tailPhase,
            tailSwingFrequency
        );

        float angle = enableTailAnimation
            ? Mathf.Sin(tailPhase) * tailSwingAmplitude
            : 0f;

        SetRotation(
            tailPivot,
            tailStartRotation,
            new Vector3(angle * 0.5f, 0f, angle)
        );
    }

    private void UpdateAttackAnimation()
    {
        if (!enableAttackAnimation ||
            enemyHealth.Definition == null)
        {
            UpdateArmAnimation();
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

        if (cycle >= 0.65f && cycle < 0.9f)
        {
            strike = Mathf.InverseLerp(
                0.65f,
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

        float angle = -attackArmAngle * strike;

        SetRotation(
            leftArmPivot,
            leftArmStartRotation,
            new Vector3(angle, 0f, 0f)
        );

        SetRotation(
            rightArmPivot,
            rightArmStartRotation,
            new Vector3(angle, 0f, 0f)
        );
    }

    private void SetRotation(
        Transform target,
        Quaternion originalRotation,
        Vector3 angles)
    {
        if (target == null)
            return;

        Quaternion targetRotation =
            originalRotation *
            Quaternion.Euler(angles);

        float blend = 1f - Mathf.Exp(
            -transitionSpeed * Time.deltaTime
        );

        target.localRotation = Quaternion.Slerp(
            target.localRotation,
            targetRotation,
            blend
        );
    }

    private void InitializeOpacity()
    {
        propertyBlock = new MaterialPropertyBlock();

        opacityTargets.Clear();

        if (transparentRenderers == null)
            return;

        foreach (Renderer target in transparentRenderers)
        {
            if (target == null)
                continue;

            Material[] materials =
                target.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                Material material = materials[i];

                if (material == null ||
                    !material.HasProperty(BaseColorId))
                {
                    continue;
                }

                opacityTargets.Add(
                    new OpacityTarget
                    {
                        renderer = target,
                        materialIndex = i,
                        originalColor =
                            material.GetColor(BaseColorId)
                    }
                );
            }
        }
    }

    private void UpdateOpacity()
    {
        opacityPhase = AdvancePhase(
            opacityPhase,
            opacityFrequency
        );

        float wave =
            (Mathf.Sin(opacityPhase) + 1f) * 0.5f;

        float minimum = Mathf.Min(
            minOpacityMultiplier,
            maxOpacityMultiplier
        );

        float maximum = Mathf.Max(
            minOpacityMultiplier,
            maxOpacityMultiplier
        );

        float multiplier = enableOpacityAnimation
            ? Mathf.Lerp(minimum, maximum, wave)
            : 1f;

        ApplyOpacity(multiplier);
    }

    private void ApplyOpacity(float multiplier)
    {
        if (propertyBlock == null)
            return;

        foreach (OpacityTarget target in opacityTargets)
        {
            if (target.renderer == null)
                continue;

            Color color = target.originalColor;

            color.a *= multiplier;

            propertyBlock.Clear();

            target.renderer.GetPropertyBlock(
                propertyBlock,
                target.materialIndex
            );

            propertyBlock.SetColor(
                BaseColorId,
                color
            );

            target.renderer.SetPropertyBlock(
                propertyBlock,
                target.materialIndex
            );
        }
    }

    private void OnDisable()
    {
        ApplyOpacity(1f);
    }
}