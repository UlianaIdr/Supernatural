using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private Transform firePoint;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private InputActionReference triggerAction;
    [SerializeField] private WeaponEffects weaponEffects;
    [SerializeField] private WeaponFeedback weaponFeedback;

    [Header("Weapon Settings")]
    [SerializeField] private WeaponDefinition startingWeapon;

    [Header("Attack Settings")]
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField, Range(0f, 1f)] private float triggerThreshold = 0.5f;

    [Header("Debug")]
    [SerializeField] private WeaponDefinition currentWeapon;
    [SerializeField] private GameObject currentWeaponModel;
    [SerializeField] private bool triggerPressed;
    [SerializeField] private float attackCooldown;
    [SerializeField] private int attackCount;

    [Header("Gameplay State")]
    [SerializeField] private bool gameplayEnabled = true;

    private bool waitForTriggerRelease;
    private bool previousTriggerPressed;

    public bool GameplayEnabled => gameplayEnabled;
    public WeaponDefinition CurrentWeapon => currentWeapon;
    public bool IsTriggerPressed => triggerPressed;

    private void Start() => EquipWeapon(startingWeapon);

    private void Update()
    {
        if (!gameplayEnabled)
            return;

        var action = triggerAction != null ? triggerAction.action : null;
        bool canRead = action != null && action.enabled;
        float value = canRead ? action.ReadValue<float>() : 0f;

        // A held trigger must be released before gameplay can resume firing.
        if (waitForTriggerRelease && (!canRead || value > 0.1f))
            return;

        waitForTriggerRelease = false;
        attackCooldown = Mathf.Max(0f, attackCooldown - Time.deltaTime);
        triggerPressed = canRead && value >= triggerThreshold;

        bool wasPressed = previousTriggerPressed;
        previousTriggerPressed = triggerPressed;

        if (!triggerPressed || attackCooldown > 0f || currentWeapon == null ||
            firePoint == null || (playerHealth != null && playerHealth.IsDead))
            return;

        if (currentWeapon.attackMode == WeaponAttackMode.Continuous ||
            (currentWeapon.attackMode == WeaponAttackMode.Single && !wasPressed))
            Attack();
    }

    public void EquipWeapon(WeaponDefinition definition)
    {
        if (definition == null || weaponHolder == null)
            return;

        if (weaponEffects != null)
            weaponEffects.StopAllEffects();

        if (currentWeaponModel != null)
        {
            currentWeaponModel.SetActive(false);
            Destroy(currentWeaponModel);
        }

        currentWeapon = definition;
        currentWeaponModel = null;
        if (definition.weaponPrefab != null)
        {
            currentWeaponModel = Instantiate(definition.weaponPrefab, weaponHolder);
            currentWeaponModel.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        Debug.Log("Equipped weapon: " + definition.weaponName);
    }

    private void Attack()
    {
        switch (currentWeapon.attackMethod)
        {
            case WeaponAttackMethod.Projectile:
                if (!ProjectileAttack())
                    return;
                break;
            case WeaponAttackMethod.Raycast:
                RaycastAttack();
                break;
            case WeaponAttackMethod.Area:
                AreaAttack();
                break;
            default:
                return;
        }

        attackCooldown = Mathf.Max(0.01f, currentWeapon.attackInterval);
        attackCount++;
        if (weaponFeedback != null)
            weaponFeedback.PlayAttackFeedback(currentWeapon);
    }

    private bool ProjectileAttack()
    {
        if (currentWeapon.projectilePrefab == null)
            return false;

        var projectile = Instantiate(currentWeapon.projectilePrefab, firePoint.position, firePoint.rotation);
        if (!projectile.TryGetComponent<WeaponProjectile>(out var controller))
        {
            Debug.LogError("WeaponProjectile component is missing.");
            Destroy(projectile);
            return false;
        }

        controller.Initialize(currentWeapon, firePoint.forward, enemyLayer);
        return true;
    }

    private void RaycastAttack()
    {
        Vector3 start = firePoint.position;
        Vector3 end = start + firePoint.forward * currentWeapon.attackRange;
        if (Physics.Raycast(start, firePoint.forward, out var hit, currentWeapon.attackRange,
                            enemyLayer, QueryTriggerInteraction.Collide))
        {
            end = hit.point;
            DamageTarget(hit.collider);
        }

        if (currentWeapon.weaponType == WeaponType.SilverBullet && weaponEffects != null)
            weaponEffects.PlaySilverBulletTrail(end);
    }

    private void AreaAttack()
    {
        Vector3 start = firePoint.position;
        Vector3 end = start + firePoint.forward * currentWeapon.attackRange;
        var targets = Physics.OverlapCapsule(start, end, currentWeapon.areaRadius,
                                             enemyLayer, QueryTriggerInteraction.Collide);
        // Multiple colliders on one enemy count as a single hit per attack.
        var damagedEnemies = new HashSet<EnemyHealth>();
        foreach (var target in targets)
            DamageTarget(target, damagedEnemies);
    }

    private void DamageTarget(Collider target, HashSet<EnemyHealth> damagedEnemies = null)
    {
        var enemy = target.GetComponentInParent<EnemyHealth>();
        if (enemy != null && !enemy.IsDead && (damagedEnemies == null || damagedEnemies.Add(enemy)))
            enemy.TakeDamage(currentWeapon.baseDamage, currentWeapon.weaponType);
    }

    public void SetGameplayEnabled(bool value)
    {
        if (gameplayEnabled == value)
            return;

        gameplayEnabled = value;
        waitForTriggerRelease = true;
        if (!value && weaponEffects != null)
            weaponEffects.StopAllEffects();
    }
}
