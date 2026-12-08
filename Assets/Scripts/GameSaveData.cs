using System;

[Serializable]
public class GameSaveData
{
    public int saveVersion = 1;

    public int lastCompletedLevel;
    public int nextLevel = 1;

    public float playerHealth = 100f;
    public float sessionTime;

    public int totalScore;
    public int enemyScore;
    public int riftScore;
    public int levelScore;

    public int totalKilledEnemies;
    public int totalClosedRifts;
    public int completedLevels;

    public int spidersKilled;
    public int flyingBatsKilled;
    public int ghostsKilled;
    public int demonsKilled;

    public string saveDate;
}