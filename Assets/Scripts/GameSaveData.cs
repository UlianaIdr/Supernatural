using System;

[Serializable]
public class GameSaveData
{
    public int saveVersion = 1;

    public int lastCompletedLevel;
    public int nextLevel = 1;

    public float playerHealth = 100f;
    public float sessionTime;

    public string saveDate;
}