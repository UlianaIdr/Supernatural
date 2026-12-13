using UnityEngine;

public enum WeaponAttackMode
{
    Single,
    Continuous
}

public enum WeaponAttackMethod
{
    Raycast,
    Projectile,
    Area
}

[CreateAssetMenu(
    fileName = "NewWeapon",
    menuName = "Otherworldly/Weapon Definition")]
public class WeaponDefinition : ScriptableObject
{
    [Header("General")]
    public string weaponName;
    public WeaponType weaponType;

    [Header("Appearance")]
    public GameObject weaponPrefab;
    public Sprite weaponIcon;

    [Header("Attack Settings")]
    public WeaponAttackMode attackMode;
    public WeaponAttackMethod attackMethod;

    [Min(0f)]
    public float baseDamage = 15f;

    [Min(0.1f)]
    public float attackRange = 3f;

    [Min(0.01f)]
    public float attackInterval = 0.8f;

    [Header("Projectile Settings")]
    public GameObject projectilePrefab;

    [Min(0.1f)]
    public float projectileSpeed = 8f;

    [Header("Area Settings")]
    [Min(0.1f)]
    public float areaRadius = 0.5f;

    [Header("Effects")]
    [Tooltip("One shot on use, or a loop while a continuous effect is held")]
    public AudioClip attackSound;
    [Range(0f, 1f)] public float soundVolume = 1f;
    public GameObject attackEffect;
    public GameObject hitEffect;

    [Header("Haptic Feedback")]
    [Range(0f, 1f)]
    public float vibrationIntensity = 0.3f;

    [Min(0f)]
    public float vibrationDuration = 0.1f;

    [Header("Level Settings")]
    [Min(1)]
    public int minLevel = 1;
}