using UnityEngine;

public class WeaponEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Transform firePoint;

    [Header("Visual Effects")]
    [SerializeField] private LineRenderer crossBeam;
    [SerializeField] private LineRenderer silverBulletTrail;
    [SerializeField] private ParticleSystem holyFireStream;

    [Header("Effect Settings")]
    [SerializeField] private LayerMask enemyLayer;

    [SerializeField, Min(0.01f)]
    private float bulletTrailDuration = 0.08f;

    [Header("Debug")]
    [SerializeField] private bool crossBeamActive;
    [SerializeField] private bool bulletTrailActive;
    [SerializeField] private bool holyFireActive;

    private RelicVisual visual;
    private float bulletTrailTimer;
    private WeaponDefinition lastWeapon;

    public bool IsEffectActive =>
        crossBeamActive ||
        bulletTrailActive ||
        holyFireActive;

    private void Start()
    {
        StopAllEffects();
    }

    private void LateUpdate()
    {
        if (weaponController == null || !weaponController.GameplayEnabled ||
            firePoint == null ||
            weaponController.CurrentWeapon == null ||
            (playerHealth != null && playerHealth.IsDead))
        {
            StopAllEffects();
            return;
        }

        var weapon = weaponController.CurrentWeapon;

        SyncWeapon(weapon);
        bool triggerHeld = weaponController.IsTriggerPressed;

        bool showCross = triggerHeld && weapon.weaponType == WeaponType.Cross;
        bool showFire = triggerHeld && weapon.weaponType == WeaponType.HolyFire;

        if (!visual || !visual.isActiveAndEnabled || visual.kind != weapon.weaponType)
            visual = weaponController.GetComponentInChildren<RelicVisual>();

        if (visual && !visual.waterDrop)
        {
            crossBeamActive = showCross;
            holyFireActive = showFire;
            visual.Show(showFire || showCross,
                showCross ? GetAttackEndPoint(weapon.attackRange) : Vector3.zero, weapon.attackRange);
        }
        else
        {
            UpdateCrossBeam(showCross, weapon);
            UpdateHolyFire(showFire, weapon);
        }

        UpdateBulletTrail();
    }

    private void SyncWeapon(WeaponDefinition weapon)
    {
        if (lastWeapon == weapon)
            return;

        StopAllEffects();
        lastWeapon = weapon;
    }

    private void UpdateCrossBeam(
        bool active,
        WeaponDefinition weapon)
    {
        if (crossBeam == null)
        {
            crossBeamActive = false;
            return;
        }

        crossBeamActive = active;

        crossBeam.enabled = crossBeamActive;

        if (!crossBeamActive)
            return;

        Vector3 start = firePoint.position;

        Vector3 end = GetAttackEndPoint(
            weapon.attackRange
        );

        crossBeam.positionCount = 2;
        crossBeam.SetPosition(0, start);
        crossBeam.SetPosition(1, end);
    }

    public void PlaySilverBulletTrail(Vector3 endPoint)
    {
        if (silverBulletTrail == null ||
            firePoint == null ||
            weaponController == null ||
            weaponController.CurrentWeapon == null)
        {
            return;
        }

        SyncWeapon(weaponController.CurrentWeapon);

        silverBulletTrail.positionCount = 2;

        silverBulletTrail.SetPosition(
            0,
            firePoint.position
        );

        silverBulletTrail.SetPosition(
            1,
            endPoint
        );

        silverBulletTrail.enabled = true;

        bulletTrailTimer = bulletTrailDuration;
        bulletTrailActive = true;
    }

    private void UpdateBulletTrail()
    {
        if (!bulletTrailActive)
            return;

        bulletTrailTimer -= Time.deltaTime;

        if (bulletTrailTimer <= 0f)
        {
            bulletTrailActive = false;

            if (silverBulletTrail != null)
                silverBulletTrail.enabled = false;
        }
    }

    private void UpdateHolyFire(
        bool active,
        WeaponDefinition weapon)
    {
        if (holyFireStream == null)
        {
            holyFireActive = false;
            return;
        }

        holyFireActive = active;

        if (holyFireActive)
        {
            var main = holyFireStream.main;

            main.startLifetime =
                weapon.attackRange / 5f;

            if (!holyFireStream.isPlaying)
                holyFireStream.Play();
        }
        else
        {
            if (holyFireStream.isPlaying)
            {
                holyFireStream.Stop(
                    true,
                    ParticleSystemStopBehavior.StopEmitting
                );
            }
        }
    }

    private Vector3 GetAttackEndPoint(float range)
    {
        Vector3 start = firePoint.position;
        Vector3 direction = firePoint.forward;

        if (Physics.Raycast(
            start,
            direction,
            out RaycastHit hit,
            range,
            enemyLayer,
            QueryTriggerInteraction.Collide))
        {
            return hit.point;
        }

        return start + direction * range;
    }

    public void StopAllEffects()
    {
        if (visual) visual.Show(false, Vector3.zero, 0);
        visual = null;
        crossBeamActive = false;
        bulletTrailActive = false;
        holyFireActive = false;

        bulletTrailTimer = 0f;

        if (crossBeam != null)
            crossBeam.enabled = false;

        if (silverBulletTrail != null)
            silverBulletTrail.enabled = false;

        if (holyFireStream != null)
        {
            holyFireStream.Stop(
                true,
                ParticleSystemStopBehavior
                    .StopEmittingAndClear
            );
        }
    }

    private void OnDisable()
    {
        StopAllEffects();
    }
}