using UnityEngine;

[DefaultExecutionOrder(100)]
public class WeaponAim : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private Transform firePoint;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private WeaponEffects weaponEffects;

    [Header("Aim Settings")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private bool showAim = true;
    [SerializeField] private bool hideAimDuringAttack = true;

    [Header("Aim Colors")]
    [SerializeField] private Color defaultColor = Color.white;
    [SerializeField] private Color targetColor = Color.red;

    [Header("Debug")]
    [SerializeField] private EnemyHealth currentTarget;
    [SerializeField] private float aimDistance;

    private Material aimMaterial;

    private void Start()
    {
        if (lineRenderer != null)
        {
            lineRenderer.positionCount = 2;
            aimMaterial = lineRenderer.material;
        }
    }

    private void LateUpdate()
    {
        if (weaponController == null ||
    !weaponController.GameplayEnabled)
        {
            if (lineRenderer != null)
                lineRenderer.enabled = false;

            return;
        }

        if (lineRenderer == null)
            return;

        bool effectActive =
            hideAimDuringAttack &&
            weaponEffects != null &&
            weaponEffects.IsEffectActive;

        if (!showAim ||
            effectActive ||
            weaponController == null ||
            firePoint == null ||
            weaponController.CurrentWeapon == null ||
            (playerHealth != null && playerHealth.IsDead))
        {
            lineRenderer.enabled = false;
            currentTarget = null;

            return;
        }

        lineRenderer.enabled = true;

        UpdateAim();
    }

    private void UpdateAim()
    {
        WeaponDefinition weapon =
            weaponController.CurrentWeapon;

        aimDistance = weapon.attackRange;

        Vector3 start = firePoint.position;

        Vector3 direction = firePoint.forward;

        Vector3 end =
            start + direction * aimDistance;

        currentTarget = null;

        if (Physics.Raycast(
            start,
            direction,
            out RaycastHit hit,
            aimDistance,
            enemyLayer,
            QueryTriggerInteraction.Collide))
        {
            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null && !enemy.IsDead)
            {
                currentTarget = enemy;

                end = hit.point;
            }
        }

        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);

        Color color = currentTarget != null
            ? targetColor
            : defaultColor;

        lineRenderer.startColor = color;
        lineRenderer.endColor = color;

        if (aimMaterial != null &&
            aimMaterial.HasProperty("_BaseColor"))
        {
            aimMaterial.SetColor(
                "_BaseColor",
                color
            );
        }
    }

    private void OnDisable()
    {
        if (lineRenderer != null)
            lineRenderer.enabled = false;
    }

    private void OnDestroy()
    {
        if (aimMaterial != null)
            Destroy(aimMaterial);
    }
}