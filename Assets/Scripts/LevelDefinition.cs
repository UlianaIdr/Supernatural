using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(
    fileName = "LevelDefinition",
    menuName = "Otherworldly/Level Definition"
)]
public class LevelDefinition : ScriptableObject
{
    [Header("General")]
    [Min(1)]
    public int levelNumber = 1;

    public string levelName = "Level 1";

    [Header("Rift Settings")]
    [Min(1)]
    public int riftCount = 2;

    [Min(0f)]
    public float riftSpawnDelay = 1f;

    public List<RiftDefinition> availableRifts = new();

    public bool guaranteeAllRiftTypes = true;

    [Header("Weapon Settings")]
    public List<WeaponDefinition> availableWeapons = new();

    public WeaponDefinition startingWeapon;

    public bool allowWeaponSwitching = false;

    [Header("Player Settings")]
    public bool restoreFullHealth = false;
    [Min(0f)]
    public float healthRestore = 25f;

    [Header("Transition Settings")]
    [Min(0f)]
    public float preparationTime = 5f;

    [Header("Rewards")]
    [Min(0)]
    public int completionScore = 100;
}