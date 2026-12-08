using UnityEngine;
using System;
using System.Collections.Generic;

public enum EnemyType
{
    Spider,
    FlyingHand,
    Demon,
    Ghost
}

public enum EnemyMovementType
{
    Ground,
    Flying
}

[Serializable]
public class WeaponEffectiveness
{
    public WeaponType weaponType;

    [Min(0f)]
    public float damageMultiplier = 1f;
}

[CreateAssetMenu(
    fileName = "NewEnemy",
    menuName = "Otherworldly/Enemy Definition")]
public class EnemyDefinition : ScriptableObject
{
    [Header("General")]
    public string enemyName;
    public EnemyType enemyType;

    [Header("Health")]
    [Min(1f)]
    public float maxHealth = 30f;

    [Header("Movement")]
    public EnemyMovementType movementType;

    [Min(0f)]
    public float moveSpeed = 0.6f;

    [Min(0f)]
    public float rotationSpeed = 8f;

    [Header("Attack")]
    [Min(0f)]
    public float attackDamage = 5f;

    [Min(0.1f)]
    public float attackInterval = 1.5f;

    [Min(0f)]
    public float attackDistance = 0.5f;

    [Header("Weapon Effectiveness")]
    public List<WeaponEffectiveness> weaponEffectiveness = new();

    [Header("Rewards")]
    [Min(0)]
    public int scoreReward = 10;

    [Header("Level Settings")]
    [Min(1)]
    public int minLevel = 1;

    public float GetDamageMultiplier(WeaponType weaponType)
    {
        foreach (WeaponEffectiveness effectiveness
                 in weaponEffectiveness)
        {
            if (effectiveness != null &&
                effectiveness.weaponType == weaponType)
            {
                return Mathf.Max(
                    0f,
                    effectiveness.damageMultiplier
                );
            }
        }

        return 1f;
    }
}