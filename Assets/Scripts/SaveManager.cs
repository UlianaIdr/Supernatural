using UnityEngine;
using System;
using System.IO;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Save Settings")]
    [SerializeField]
    private string saveFileName = "otherworldly_save.json";

    [SerializeField, Min(2)]
    private int totalLevels = 10;

    [Header("Save Status")]
    [SerializeField]
    private bool hasSavedGame;

    [SerializeField]
    private GameSaveData currentSave;

    [Header("Debug Settings")]
    [SerializeField]
    private bool showDebugLogs = true;

    private const int CurrentSaveVersion = 1;

    public bool HasSavedGame => hasSavedGame;

    public string SavePath =>
        Path.Combine(
            Application.persistentDataPath,
            saveFileName
        );

    public event Action<bool> OnSaveAvailabilityChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        RefreshSaveStatus();
    }

    public bool SaveGame(GameSaveData data)
    {
        if (data == null)
            return false;

        data.saveVersion = CurrentSaveVersion;

        data.saveDate =
            DateTime.UtcNow.ToString("o");

        if (!IsValidSave(data))
        {
            Debug.LogError(
                "SaveManager: Invalid save data."
            );

            return false;
        }

        string temporaryPath = SavePath + ".tmp";

        try
        {
            Directory.CreateDirectory(
                Application.persistentDataPath
            );

            string json = JsonUtility.ToJson(
                data,
                true
            );

            File.WriteAllText(
                temporaryPath,
                json
            );

            File.Copy(
                temporaryPath,
                SavePath,
                true
            );

            File.Delete(temporaryPath);

            currentSave =
                JsonUtility.FromJson<GameSaveData>(json);

            SetSaveAvailability(true);

            if (showDebugLogs)
            {
                Debug.Log(
                    $"Game saved. Next level: " +
                    $"{data.nextLevel}"
                );
            }

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"SaveManager: Save failed. " +
                $"{exception.Message}"
            );

            RefreshSaveStatus();

            return false;
        }
    }

    public bool TryLoadGame(out GameSaveData data)
    {
        data = null;

        try
        {
            if (!File.Exists(SavePath))
            {
                currentSave = null;

                SetSaveAvailability(false);

                return false;
            }

            string json =
                File.ReadAllText(SavePath);

            GameSaveData loadedData =
                JsonUtility.FromJson<GameSaveData>(
                    json
                );

            if (!IsValidSave(loadedData))
            {
                currentSave = null;

                SetSaveAvailability(false);

                Debug.LogWarning(
                    "SaveManager: Save data is invalid."
                );

                return false;
            }

            currentSave = loadedData;

            data =
                JsonUtility.FromJson<GameSaveData>(json);

            SetSaveAvailability(true);

            if (showDebugLogs)
            {
                Debug.Log(
                    $"Game loaded. Next level: " +
                    $"{data.nextLevel}"
                );
            }

            return true;
        }
        catch (Exception exception)
        {
            currentSave = null;

            SetSaveAvailability(false);

            Debug.LogError(
                $"SaveManager: Load failed. " +
                $"{exception.Message}"
            );

            return false;
        }
    }

    public void RefreshSaveStatus()
    {
        TryLoadGame(out _);
    }

    public bool DeleteSave()
    {
        try
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }

            string temporaryPath =
                SavePath + ".tmp";

            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }

            currentSave = null;

            SetSaveAvailability(false);

            if (showDebugLogs)
            {
                Debug.Log("Saved game deleted.");
            }

            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError(
                $"SaveManager: Delete failed. " +
                $"{exception.Message}"
            );

            RefreshSaveStatus();

            return false;
        }
    }

    private bool IsValidSave(GameSaveData data)
    {
        if (data == null)
            return false;

        if (data.saveVersion != CurrentSaveVersion)
            return false;

        if (data.lastCompletedLevel < 1 ||
            data.lastCompletedLevel >= totalLevels)
        {
            return false;
        }

        if (data.nextLevel !=
            data.lastCompletedLevel + 1)
        {
            return false;
        }

        if (data.nextLevel > totalLevels)
            return false;

        if (data.completedLevels !=
            data.lastCompletedLevel)
        {
            return false;
        }

        if (float.IsNaN(data.playerHealth) ||
            float.IsInfinity(data.playerHealth) ||
            data.playerHealth <= 0f)
        {
            return false;
        }

        if (float.IsNaN(data.sessionTime) ||
            float.IsInfinity(data.sessionTime) ||
            data.sessionTime < 0f)
        {
            return false;
        }

        if (data.totalScore < 0 ||
            data.enemyScore < 0 ||
            data.riftScore < 0 ||
            data.levelScore < 0)
        {
            return false;
        }

        long calculatedScore =
            (long)data.enemyScore +
            data.riftScore +
            data.levelScore;

        if (data.totalScore != calculatedScore)
            return false;

        if (data.totalKilledEnemies < 0 ||
            data.totalClosedRifts < 0 ||
            data.spidersKilled < 0 ||
            data.flyingBatsKilled < 0 ||
            data.ghostsKilled < 0 ||
            data.demonsKilled < 0)
        {
            return false;
        }

        long calculatedKills =
            (long)data.spidersKilled +
            data.flyingBatsKilled +
            data.ghostsKilled +
            data.demonsKilled;

        if (data.totalKilledEnemies != calculatedKills)
            return false;

        return true;
    }

    private void SetSaveAvailability(bool value)
    {
        bool changed =
            hasSavedGame != value;

        hasSavedGame = value;

        if (changed)
        {
            OnSaveAvailabilityChanged?.Invoke(
                hasSavedGame
            );
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}