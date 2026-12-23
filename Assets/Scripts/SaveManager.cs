using System;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private const int CurrentSaveVersion = 1;

    [Header("Save Settings")]
    [SerializeField] private string saveFileName = "otherworldly_save.json";
    [SerializeField, Min(2)] private int totalLevels = 10;

    [Header("Save Status")]
    [SerializeField] private bool hasSavedGame;
    [SerializeField] private GameSaveData currentSave;

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs = true;

    public static SaveManager Instance { get; private set; }
    public bool HasSavedGame => hasSavedGame;
    public string SavePath => Path.Combine(Application.persistentDataPath, saveFileName);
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

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public bool SaveGame(GameSaveData data)
    {
        if (data == null)
            return false;

        data.saveVersion = CurrentSaveVersion;
        data.saveDate = DateTime.UtcNow.ToString("o");

        if (!IsValidSave(data))
        {
            Debug.LogError("SaveManager: Invalid save data.");
            return false;
        }

        try
        {
            Directory.CreateDirectory(Application.persistentDataPath);
            string temporaryPath = SavePath + ".tmp";
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(temporaryPath, json);
            File.Copy(temporaryPath, SavePath, true);
            File.Delete(temporaryPath);

            SetCurrentSave(JsonUtility.FromJson<GameSaveData>(json));
            if (showDebugLogs)
                Debug.Log($"Game saved. Next level: {data.nextLevel}");
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveManager: Save failed. {exception.Message}");
            RefreshSaveStatus();
            return false;
        }
    }

    public bool TryLoadGame(out GameSaveData data)
    {
        data = null;
        try
        {
            if (File.Exists(SavePath))
            {
                string json = File.ReadAllText(SavePath);
                var loaded = JsonUtility.FromJson<GameSaveData>(json);
                if (IsValidSave(loaded))
                {
                    // Keep the Inspector snapshot independent of the caller's data.
                    data = JsonUtility.FromJson<GameSaveData>(json);
                    SetCurrentSave(loaded);
                    if (showDebugLogs)
                        Debug.Log($"Game loaded. Next level: {data.nextLevel}");
                    return true;
                }

                Debug.LogWarning("SaveManager: Save data is invalid.");
            }
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveManager: Load failed. {exception.Message}");
        }

        SetCurrentSave(null);
        return false;
    }

    public void RefreshSaveStatus() => TryLoadGame(out _);

    public bool DeleteSave()
    {
        try
        {
            File.Delete(SavePath);
            File.Delete(SavePath + ".tmp");
            SetCurrentSave(null);
            if (showDebugLogs)
                Debug.Log("Saved game deleted.");
            return true;
        }
        catch (Exception exception)
        {
            Debug.LogError($"SaveManager: Delete failed. {exception.Message}");
            RefreshSaveStatus();
            return false;
        }
    }

    private bool IsValidSave(GameSaveData data)
    {
        return data != null && data.saveVersion == CurrentSaveVersion &&
               data.lastCompletedLevel >= 1 && data.lastCompletedLevel < totalLevels &&
               data.nextLevel == data.lastCompletedLevel + 1 &&
               float.IsFinite(data.playerHealth) && data.playerHealth > 0f &&
               float.IsFinite(data.sessionTime) && data.sessionTime >= 0f;
    }

    private void SetCurrentSave(GameSaveData data)
    {
        currentSave = data;
        bool available = data != null;
        if (hasSavedGame == available)
            return;

        hasSavedGame = available;
        OnSaveAvailabilityChanged?.Invoke(available);
    }
}
