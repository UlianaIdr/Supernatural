using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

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

    [SerializeField, Range(0f, 1f)]
    private float triggerThreshold = 0.5f;

    [Header("Debug")]
    [SerializeField] private WeaponDefinition currentWeapon;
    [SerializeField] private GameObject currentWeaponModel;
    [SerializeField] private bool triggerPressed;
    [SerializeField] private float attackCooldown;
    [SerializeField] private int attackCount;

    [Header("Gameplay State")]
    [SerializeField] private bool gameplayEnabled = true;

    private bool waitForTriggerRelease;

    public bool GameplayEnabled => gameplayEnabled;

    private bool previousTriggerPressed;

    public WeaponDefinition CurrentWeapon =>
        currentWeapon;

    public bool IsTriggerPressed =>
        triggerPressed;

    private void Start()
    {
        if (startingWeapon != null)
            EquipWeapon(startingWeapon);
    }

    private void Update()
    {
        if (!gameplayEnabled)
            return;

        if (waitForTriggerRelease)
        {
            if (triggerAction == null ||
                triggerAction.action == null ||
                !triggerAction.action.enabled ||
                triggerAction.action.ReadValue<float>() > 0.1f)
            {
                return;
            }

            waitForTriggerRelease = false;
        }

        attackCooldown = Mathf.Max(
            0f,
            attackCooldown - Time.deltaTime
        );

        UpdateInput();

        if (currentWeapon == null ||
            firePoint == null ||
            (playerHealth != null && playerHealth.IsDead))
        {
            previousTriggerPressed = triggerPressed;
            return;
        }

        bool shouldAttack = false;

        switch (currentWeapon.attackMode)
        {
            case WeaponAttackMode.Single:

                shouldAttack =
                    triggerPressed &&
                    !previousTriggerPressed;

                break;

            case WeaponAttackMode.Continuous:

                shouldAttack = triggerPressed;

                break;
        }

        if (shouldAttack && attackCooldown <= 0f)
        {
            Attack();
        }

        previousTriggerPressed = triggerPressed;
    }

    private void UpdateInput()
    {
        triggerPressed =
            triggerAction != null &&
            triggerAction.action != null &&
            triggerAction.action.enabled &&
            triggerAction.action.ReadValue<float>()
                >= triggerThreshold;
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
            currentWeaponModel = Instantiate(
                definition.weaponPrefab,
                weaponHolder
            );

            currentWeaponModel.transform.localPosition =
                Vector3.zero;

            currentWeaponModel.transform.localRotation =
                Quaternion.identity;
        }

        Debug.Log(
            "Equipped weapon: " + definition.weaponName
        );
    }

    private void Attack()
    {
        bool attackPerformed = false;

        switch (currentWeapon.attackMethod)
        {
            case WeaponAttackMethod.Projectile:

                attackPerformed = ProjectileAttack();

                break;

            case WeaponAttackMethod.Raycast:

                RaycastAttack();

                attackPerformed = true;

                break;

            case WeaponAttackMethod.Area:

                AreaAttack();

                attackPerformed = true;

                break;
        }

        if (!attackPerformed)
            return;

        attackCooldown = Mathf.Max(
            0.01f,
            currentWeapon.attackInterval
        );

        attackCount++;

        if (weaponFeedback != null)
        {
            weaponFeedback.PlayAttackFeedback(
                currentWeapon
            );
        }
    }

    private bool ProjectileAttack()
    {
        if (currentWeapon.projectilePrefab == null)
            return false;

        GameObject projectile = Instantiate(
            currentWeapon.projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );

        WeaponProjectile projectileController =
            projectile.GetComponent<WeaponProjectile>();

        if (projectileController == null)
        {
            Debug.LogError(
                "WeaponProjectile component is missing."
            );

            Destroy(projectile);

            return false;
        }

        projectileController.Initialize(
            currentWeapon,
            firePoint.forward,
            enemyLayer
        );

        return true;
    }

    private void RaycastAttack()
    {
        Vector3 start = firePoint.position;

        Vector3 end = start +
            firePoint.forward * currentWeapon.attackRange;

        if (Physics.Raycast(
            start,
            firePoint.forward,
            out RaycastHit hit,
            currentWeapon.attackRange,
            enemyLayer,
            QueryTriggerInteraction.Collide))
        {
            end = hit.point;

            EnemyHealth enemy =
                hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null && !enemy.IsDead)
            {
                enemy.TakeDamage(
                    currentWeapon.baseDamage,
                    currentWeapon.weaponType
                );
            }
        }

        if (currentWeapon.weaponType ==
            WeaponType.SilverBullet &&
            weaponEffects != null)
        {
            weaponEffects.PlaySilverBulletTrail(end);
        }
    }

    private void AreaAttack()
    {
        Vector3 start = firePoint.position;

        Vector3 end = start +
            firePoint.forward * currentWeapon.attackRange;

        Collider[] targets = Physics.OverlapCapsule(
            start,
            end,
            currentWeapon.areaRadius,
            enemyLayer,
            QueryTriggerInteraction.Collide
        );

        HashSet<EnemyHealth> damagedEnemies = new();

        foreach (Collider target in targets)
        {
            EnemyHealth enemy =
                target.GetComponentInParent<EnemyHealth>();

            if (enemy == null || enemy.IsDead)
                continue;

            if (damagedEnemies.Add(enemy))
            {
                enemy.TakeDamage(
                    currentWeapon.baseDamage,
                    currentWeapon.weaponType
                );
            }
        }
    }

    public void SetGameplayEnabled(bool value)
    {
        if (gameplayEnabled == value)
            return;

        gameplayEnabled = value;

        waitForTriggerRelease = true;

        if (!value && weaponEffects != null)
        {
            weaponEffects.StopAllEffects();
        }
    }
}