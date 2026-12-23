using UnityEngine;
using System;
using System.Collections.Generic;

public enum GameState
{
    MainMenu,
    Settings,
    WaitingForSurfaces,
    Tutorial,
    Playing,
    LevelCompleted,
    GameOver,
    Victory,
    GenerationFailed
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Manager References")]
    [SerializeField] private SurfaceManager surfaceManager;
    [SerializeField] private RiftSpawner riftSpawner;
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private SaveManager saveManager;

    [Header("Player References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private WeaponSwitcher weaponSwitcher;
    [SerializeField] private RiftClosingDevice riftClosingDevice;

    [Header("Level Settings")]
    [SerializeField] private List<LevelDefinition> levels = new();
    [SerializeField, Min(0)] private int tutorialLevelCount = 5;
    [SerializeField, Min(1f)] private float surfaceWaitTimeout = 30f;

    [Header("Current Game State")]
    [SerializeField] private GameState currentState = GameState.MainMenu;
    [SerializeField] private bool sessionActive;
    [SerializeField] private int currentLevel;
    [SerializeField] private int currentLevelIndex = -1;
    [SerializeField] private LevelDefinition currentDefinition;

    [Header("Timers")]
    [SerializeField] private float sessionTime;
    [SerializeField] private float currentLevelTime;
    [SerializeField] private float surfaceWaitTime;

    [Header("Save Status")]
    [SerializeField] private bool checkpointSaved;

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs = true;
    [SerializeField] private string lastError;

    private int completionCheckFrames;
    private bool continuationBlocked;

    public GameState CurrentState => currentState;
    public int CurrentLevel => currentLevel;
    public int TotalLevels => levels.Count;
    public bool SessionActive => sessionActive;
    public float SessionTime => sessionTime;
    public float CurrentLevelTime => currentLevelTime;
    public LevelDefinition CurrentDefinition => currentDefinition;
    public string LastError => lastError;
    public bool CheckpointSaved => checkpointSaved;
    public bool IsPlaying => currentState == GameState.Playing;
    public bool CanContinueGame => !continuationBlocked && saveManager != null && saveManager.HasSavedGame;

    public event Action<GameState> OnGameStateChanged;
    public event Action<LevelDefinition> OnLevelStarted;
    public event Action<LevelDefinition> OnLevelCompleted;
    public event Action OnVictory;
    public event Action OnGameOver;
    public event Action<string> OnGenerationFailed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        FindMissing(ref surfaceManager);
        FindMissing(ref riftSpawner);
        FindMissing(ref enemyManager);
        FindMissing(ref saveManager);
        FindMissing(ref playerHealth);
        FindMissing(ref weaponController);
        FindMissing(ref weaponSwitcher);
        FindMissing(ref riftClosingDevice);
    }

    private static void FindMissing<T>(ref T component) where T : Component
    {
        if (component == null)
            component = FindFirstObjectByType<T>();
    }

    private void Start()
    {
        SetGameplayEnabled(false);
        if (playerHealth != null)
            playerHealth.OnPlayerDied += HandlePlayerDeath;
        if (saveManager != null)
            saveManager.RefreshSaveStatus();

        sessionActive = false;
        SetState(GameState.MainMenu);
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnPlayerDied -= HandlePlayerDeath;
        if (Instance == this)
            Instance = null;
    }

    private bool ValidateGame()
    {
        if (!surfaceManager || !riftSpawner || !enemyManager || !saveManager ||
            !playerHealth || !weaponController || !weaponSwitcher || !riftClosingDevice)
        {
            FailSession("Не подключены необходимые компоненты игры.");
            return false;
        }

        if (ValidateLevels())
            return true;

        FailSession("Некорректные настройки уровней.");
        return false;
    }

    private bool ValidateLevels()
    {
        if (levels == null || levels.Count != 10)
            return false;

        for (int i = 0; i < levels.Count; i++)
        {
            var level = levels[i];
            if (level == null || level.levelNumber != i + 1 || level.riftCount <= 0)
                return false;

            var rifts = level.availableRifts;
            if (rifts == null || rifts.Count == 0 ||
                rifts.Exists(r => r == null || r.riftPrefab == null || r.enemyPrefab == null))
                return false;

            var weapons = level.availableWeapons;
            if (weapons == null || level.startingWeapon == null || !weapons.Contains(level.startingWeapon) ||
                weapons.Exists(w => w == null || w.weaponPrefab == null))
                return false;
        }
        return true;
    }

    public void StartNewGame()
    {
        if (currentState != GameState.MainMenu && currentState != GameState.GameOver &&
            currentState != GameState.Victory)
            return;

        if (!ValidateGame())
            return;

        if (!InvalidateCheckpoint())
        {
            FailSession("Не удалось удалить старое сохранение.");
            return;
        }

        BeginSession(null);
    }

    public void RestartGame() => StartNewGame();

    public void ContinueGame()
    {
        if (currentState != GameState.MainMenu && currentState != GameState.LevelCompleted)
            return;

        if (!ValidateGame() || !CanContinueGame)
            return;

        if (!saveManager.TryLoadGame(out var data))
        {
            FailSession("Не удалось загрузить сохранение.");
            return;
        }

        BeginSession(data);
    }

    private void BeginSession(GameSaveData data)
    {
        sessionActive = false;
        ResetGameplay();
        if (data == null)
            playerHealth.ResetHealth();
        else
            playerHealth.RestoreSavedHealth(data.playerHealth);

        sessionTime = data?.sessionTime ?? 0f;
        checkpointSaved = data != null;
        int levelNumber = data?.nextLevel ?? 1;
        if (levelNumber < 1 || levelNumber > levels.Count)
        {
            FailSession("Некорректный номер уровня.");
            return;
        }

        currentLevelIndex = levelNumber - 1;
        currentDefinition = levels[currentLevelIndex];
        currentLevel = currentDefinition.levelNumber;
        currentLevelTime = 0f;
        surfaceWaitTime = 0f;
        completionCheckFrames = 0;
        lastError = string.Empty;
        sessionActive = true;
        SetState(GameState.WaitingForSurfaces);
    }

    private void LateUpdate()
    {
        if (!sessionActive)
            return;

        if (playerHealth != null && playerHealth.IsDead)
            HandlePlayerDeath();
        else if (currentState == GameState.WaitingForSurfaces)
            UpdateWaitingForSurfaces();
        else if (IsPlaying)
            UpdatePlaying();
    }

    private void UpdateWaitingForSurfaces()
    {
        if (surfaceManager.IsReady)
        {
            PrepareLevel();
            return;
        }

        surfaceWaitTime += Time.unscaledDeltaTime;
        if (surfaceWaitTime >= surfaceWaitTimeout)
            FailSession("Не удалось обнаружить поверхности комнаты.");
    }

    private void PrepareLevel()
    {
        float healing = currentDefinition.restoreFullHealth
            ? playerHealth.MaxHealth
            : currentDefinition.healthRestore;
        playerHealth.Heal(healing);

        ResetGameplay();
        weaponSwitcher.ConfigureLevel(currentDefinition);
        weaponSwitcher.SetGameplayEnabled(false);
        if (weaponSwitcher.AvailableWeaponCount == 0 ||
            weaponController.CurrentWeapon != currentDefinition.startingWeapon)
        {
            FailSession("Не удалось настроить оружие.");
            return;
        }

        if (currentLevel <= tutorialLevelCount)
        {
            SetState(GameState.Tutorial);
            if (showDebugLogs)
                Debug.Log($"Tutorial opened: Level {currentLevel}");
        }
        else
        {
            BeginLevel();
        }
    }

    public void StartTutorialLevel()
    {
        if (currentState == GameState.Tutorial)
            BeginLevel();
    }

    private void BeginLevel()
    {
        if (!sessionActive)
            return;

        if (playerHealth.IsDead)
        {
            HandlePlayerDeath();
            return;
        }

        riftSpawner.StartLevel(currentDefinition);
        if (riftSpawner.GenerationFailed)
        {
            FailSession("Не удалось запустить генерацию разломов.");
            return;
        }

        SetGameplayEnabled(true);
        SetState(GameState.Playing);
        OnLevelStarted?.Invoke(currentDefinition);
        if (showDebugLogs)
            Debug.Log($"Level {currentLevel} started.");
    }

    private void UpdatePlaying()
    {
        if (riftSpawner.GenerationFailed)
        {
            FailSession($"Ошибка генерации на уровне {currentLevel}.");
            return;
        }

        sessionTime += Time.deltaTime;
        currentLevelTime += Time.deltaTime;

        // Require two consecutive clear frames before ending the level.
        bool cleared = riftSpawner.GenerationCompleted && !riftSpawner.IsSpawning &&
            riftSpawner.ActiveRiftCount == 0 && riftSpawner.ClosedRiftCount == riftSpawner.PlannedRiftCount &&
            !enemyManager.HasActiveEnemies;

        completionCheckFrames = cleared ? completionCheckFrames + 1 : 0;
        if (completionCheckFrames >= 2)
            CompleteCurrentLevel();
    }

    private void CompleteCurrentLevel()
    {
        if (currentLevel >= levels.Count)
        {
            FinishGame(GameState.Victory);
            return;
        }

        StopSession();
        checkpointSaved = SaveCurrentProgress();
        continuationBlocked = !checkpointSaved;
        if (!checkpointSaved)
        {
            FailSession("Не удалось сохранить игровой прогресс.");
            return;
        }

        SetState(GameState.LevelCompleted);
        OnLevelCompleted?.Invoke(currentDefinition);
        if (showDebugLogs)
            Debug.Log($"Level {currentLevel} completed.");
    }

    private bool SaveCurrentProgress()
    {
        if (saveManager == null || playerHealth == null || playerHealth.IsDead ||
            currentLevel < 1 || currentLevel >= levels.Count)
            return false;

        return saveManager.SaveGame(new GameSaveData
        {
            lastCompletedLevel = currentLevel,
            nextLevel = currentLevel + 1,
            playerHealth = playerHealth.CurrentHealth,
            sessionTime = this.sessionTime
        });
    }

    private bool InvalidateCheckpoint()
    {
        checkpointSaved = false;
        continuationBlocked = true;
        bool deleted = saveManager != null && saveManager.DeleteSave();
        continuationBlocked = !deleted;
        return deleted;
    }

    private void HandlePlayerDeath()
    {
        if (sessionActive)
            FinishGame(GameState.GameOver);
    }

    private void FinishGame(GameState result)
    {
        sessionActive = false;
        SetGameplayEnabled(false);
        bool deleted = InvalidateCheckpoint();
        ClearGameplayObjects();

        bool won = result == GameState.Victory;
        if (!deleted)
        {
            lastError = won ? "Не удалось удалить сохранение после победы."
                            : "Не удалось удалить сохранение после поражения.";
            Debug.LogError(lastError);
        }

        SetState(result);
        if (won)
            OnVictory?.Invoke();
        else
            OnGameOver?.Invoke();

        if (showDebugLogs)
            Debug.Log(won ? "FINAL VICTORY" : "GAME OVER");
    }

    public void ReturnToMainMenu()
    {
        if (currentState != GameState.LevelCompleted && currentState != GameState.GameOver &&
            currentState != GameState.Victory && currentState != GameState.Settings &&
            currentState != GameState.GenerationFailed)
            return;

        StopSession();
        if (weaponSwitcher != null)
            weaponSwitcher.ClearAvailableWeapons();

        if (saveManager != null && !continuationBlocked)
        {
            saveManager.RefreshSaveStatus();
            checkpointSaved = saveManager.HasSavedGame;
        }

        currentLevel = 0;
        currentLevelIndex = -1;
        currentDefinition = null;
        SetState(GameState.MainMenu);
    }

    public void OpenSettings()
    {
        if (currentState == GameState.MainMenu)
            SetState(GameState.Settings);
    }

    public void CloseSettings()
    {
        if (currentState == GameState.Settings)
            ReturnToMainMenu();
    }

    public void QuitGame()
    {
        if (currentState != GameState.MainMenu)
            return;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void FailSession(string message)
    {
        lastError = message;
        StopSession();
        SetState(GameState.GenerationFailed);
        OnGenerationFailed?.Invoke(message);
        Debug.LogError($"LevelManager: {message}", this);
    }

    private void SetGameplayEnabled(bool value)
    {
        if (weaponController != null)
            weaponController.SetGameplayEnabled(value);
        if (weaponSwitcher != null)
            weaponSwitcher.SetGameplayEnabled(value);
        if (riftClosingDevice != null)
            riftClosingDevice.SetGameplayEnabled(value);
    }

    private void ResetGameplay()
    {
        SetGameplayEnabled(false);
        ClearGameplayObjects();
        enemyManager.ResetStatistics();
        riftSpawner.ResetStatistics();
    }

    private void StopSession()
    {
        sessionActive = false;
        SetGameplayEnabled(false);
        ClearGameplayObjects();
    }

    private void ClearGameplayObjects()
    {
        if (riftSpawner != null)
        {
            riftSpawner.StopSpawning();
            riftSpawner.ClearRifts();
        }

        if (enemyManager != null)
            enemyManager.ClearAllEnemies();

        ClearRemaining<EnemyHealth>();
        ClearRemaining<WeaponProjectile>();
    }

    private static void ClearRemaining<T>() where T : Component
    {
        foreach (var item in FindObjectsByType<T>(FindObjectsSortMode.None))
        {
            if (item == null)
                continue;

            item.gameObject.SetActive(false);
            Destroy(item.gameObject);
        }
    }

    private void SetState(GameState newState)
    {
        currentState = newState;
        OnGameStateChanged?.Invoke(currentState);
        if (showDebugLogs)
            Debug.Log($"Game state: {currentState}");
    }
}
