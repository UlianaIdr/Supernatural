using UnityEngine;

public enum RiftType
{
    Spider,
    FlyingHand,
    Demon,
    Ghost
}

[CreateAssetMenu(
    fileName = "NewRift",
    menuName = "Otherworldly/Rift Definition")]
public class RiftDefinition : ScriptableObject
{
    [Header("General")]
    public string riftName;
    public RiftType riftType;
    public SurfaceType surfaceType;

    [Header("Appearance")]
    public GameObject riftPrefab;
    public Vector2 riftSize = new Vector2(0.6f, 0.6f);

    [Header("Enemy Settings")]
    public GameObject enemyPrefab;

    [Min(0.1f)]
    public float enemySpawnInterval = 5f;

    [Min(1)]
    public int maxActiveEnemies = 3;

    [Header("Closing Settings")]
    [Min(0.1f)]
    public float closingTime = 3f;

    [Header("Level Settings")]
    [Min(1)]
    public int minLevel = 1;

    [Header("Rewards")]
    [Min(0)]
    public int scoreReward = 30;
}