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
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private SaveManager saveManager;

    [Header("Player References")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private WeaponSwitcher weaponSwitcher;
    [SerializeField] private RiftClosingDevice riftClosingDevice;

    [Header("Level Settings")]
    [SerializeField]
    private List<LevelDefinition> levels = new();

    [SerializeField, Min(0)]
    private int tutorialLevelCount = 5;

    [SerializeField, Min(1f)]
    private float surfaceWaitTimeout = 30f;

    [Header("Current Game State")]
    [SerializeField]
    private GameState currentState = GameState.MainMenu;

    [SerializeField] private bool sessionActive;

    [SerializeField] private int currentLevel;
    [SerializeField] private int currentLevelIndex = -1;

    [SerializeField]
    private LevelDefinition currentDefinition;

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

    public LevelDefinition CurrentDefinition =>
        currentDefinition;

    public string LastError => lastError;

    public bool CheckpointSaved => checkpointSaved;

    public bool IsPlaying =>
        currentState == GameState.Playing;

    public bool CanContinueGame =>
        !continuationBlocked &&
        saveManager != null &&
        saveManager.HasSavedGame;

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

        FindReferences();
    }

    private void Start()
    {
        SetGameplayEnabled(false);

        if (scoreManager != null)
            scoreManager.SetScoringEnabled(false);

        if (playerHealth != null)
        {
            playerHealth.OnPlayerDied += HandlePlayerDeath;
        }

        if (saveManager != null)
            saveManager.RefreshSaveStatus();

        sessionActive = false;

        SetState(GameState.MainMenu);
    }

    private void FindReferences()
    {
        if (surfaceManager == null)
            surfaceManager =
                FindFirstObjectByType<SurfaceManager>();

        if (riftSpawner == null)
            riftSpawner =
                FindFirstObjectByType<RiftSpawner>();

        if (enemyManager == null)
            enemyManager =
                FindFirstObjectByType<EnemyManager>();

        if (scoreManager == null)
            scoreManager =
                FindFirstObjectByType<ScoreManager>();

        if (saveManager == null)
            saveManager =
                FindFirstObjectByType<SaveManager>();

        if (playerHealth == null)
            playerHealth =
                FindFirstObjectByType<PlayerHealth>();

        if (weaponController == null)
            weaponController =
                FindFirstObjectByType<WeaponController>();

        if (weaponSwitcher == null)
            weaponSwitcher =
                FindFirstObjectByType<WeaponSwitcher>();

        if (riftClosingDevice == null)
            riftClosingDevice =
                FindFirstObjectByType<RiftClosingDevice>();
    }

    private bool ValidateReferences()
    {
        return surfaceManager != null &&
               riftSpawner != null &&
               enemyManager != null &&
               scoreManager != null &&
               saveManager != null &&
               playerHealth != null &&
               weaponController != null &&
               weaponSwitcher != null &&
               riftClosingDevice != null;
    }

    private bool ValidateLevels()
    {
        if (levels == null || levels.Count != 10)
            return false;

        for (int i = 0; i < levels.Count; i++)
        {
            LevelDefinition definition = levels[i];

            if (definition == null ||
                definition.levelNumber != i + 1)
            {
                return false;
            }

            if (definition.riftCount <= 0 ||
                definition.availableRifts == null ||
                definition.availableRifts.Count == 0)
            {
                return false;
            }

            foreach (RiftDefinition rift in
                     definition.availableRifts)
            {
                if (rift == null ||
                    rift.riftPrefab == null ||
                    rift.enemyPrefab == null)
                {
                    return false;
                }
            }

            if (definition.availableWeapons == null ||
                definition.availableWeapons.Count == 0 ||
                definition.startingWeapon == null)
            {
                return false;
            }

            if (!definition.availableWeapons.Contains(
                    definition.startingWeapon))
            {
                return false;
            }

            foreach (WeaponDefinition weapon in
                     definition.availableWeapons)
            {
                if (weapon == null ||
                    weapon.weaponPrefab == null)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool ValidateGame()
    {
        if (!ValidateReferences())
        {
            FailSession(
                "Не подключены необходимые компоненты игры."
            );

            return false;
        }

        if (!ValidateLevels())
        {
            FailSession(
                "Некорректные настройки уровней."
            );

            return false;
        }

        return true;
    }

    public void StartNewGame()
    {
        if (currentState != GameState.MainMenu &&
            currentState != GameState.GameOver &&
            currentState != GameState.Victory)
        {
            return;
        }

        if (!ValidateGame())
            return;

        if (!InvalidateCheckpoint())
        {
            FailSession(
                "Не удалось удалить старое сохранение."
            );

            return;
        }

        sessionActive = false;

        SetGameplayEnabled(false);

        scoreManager.SetScoringEnabled(false);

        ClearGameplayObjects();

        scoreManager.ResetScore();
        enemyManager.ResetStatistics();
        riftSpawner.ResetStatistics();

        playerHealth.ResetHealth();

        sessionTime = 0f;
        currentLevelTime = 0f;

        checkpointSaved = false;

        BeginSessionFromLevel(1);
    }

    public void ContinueGame()
    {
        if (currentState != GameState.MainMenu &&
            currentState != GameState.LevelCompleted)
        {
            return;
        }

        if (!ValidateGame())
            return;

        if (!CanContinueGame)
            return;

        if (!saveManager.TryLoadGame(
                out GameSaveData data))
        {
            FailSession(
                "Не удалось загрузить сохранение."
            );

            return;
        }

        sessionActive = false;

        SetGameplayEnabled(false);

        scoreManager.SetScoringEnabled(false);

        ClearGameplayObjects();

        enemyManager.ResetStatistics();
        riftSpawner.ResetStatistics();

        playerHealth.RestoreSavedHealth(
            data.playerHealth
        );

        scoreManager.RestoreSaveData(data);

        sessionTime = data.sessionTime;

        checkpointSaved = true;

        BeginSessionFromLevel(data.nextLevel);
    }

    private void BeginSessionFromLevel(int levelNumber)
    {
        if (levelNumber < 1 ||
            levelNumber > levels.Count)
        {
            FailSession(
                "Некорректный номер уровня."
            );

            return;
        }

        currentLevelIndex = levelNumber - 1;

        currentDefinition =
            levels[currentLevelIndex];

        currentLevel =
            currentDefinition.levelNumber;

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

        if (playerHealth != null &&
            playerHealth.IsDead)
        {
            FinishGameOver();
            return;
        }

        switch (currentState)
        {
            case GameState.WaitingForSurfaces:

                UpdateWaitingForSurfaces();

                break;

            case GameState.Playing:

                UpdatePlaying();

                break;
        }
    }

    private void UpdateWaitingForSurfaces()
    {
        if (surfaceManager.IsReady)
        {
            PrepareLevel(currentLevelIndex);

            return;
        }

        surfaceWaitTime += Time.unscaledDeltaTime;

        if (surfaceWaitTime >= surfaceWaitTimeout)
        {
            FailSession(
                "Не удалось обнаружить поверхности комнаты."
            );
        }
    }

    private void PrepareLevel(int index)
    {
        if (currentDefinition.restoreFullHealth)
        {
            playerHealth.Heal(
                playerHealth.MaxHealth
            );
        }
        else if (currentDefinition.healthRestore > 0f)
        {
            playerHealth.Heal(
                currentDefinition.healthRestore
            );
        }

        SetGameplayEnabled(false);

        scoreManager.SetScoringEnabled(false);

        ClearGameplayObjects();

        enemyManager.ResetStatistics();
        riftSpawner.ResetStatistics();

        currentLevelIndex = index;

        currentDefinition =
            levels[currentLevelIndex];

        currentLevel =
            currentDefinition.levelNumber;

        currentLevelTime = 0f;
        completionCheckFrames = 0;

        if (currentDefinition.healthRestore > 0f)
        {
            playerHealth.Heal(
                currentDefinition.healthRestore
            );
        }

        weaponSwitcher.ConfigureLevel(
            currentDefinition
        );

        weaponSwitcher.SetGameplayEnabled(false);

        if (weaponSwitcher.AvailableWeaponCount == 0 ||
            weaponController.CurrentWeapon !=
            currentDefinition.startingWeapon)
        {
            FailSession(
                "Не удалось настроить оружие."
            );

            return;
        }

        if (currentLevel <= tutorialLevelCount)
        {
            SetState(GameState.Tutorial);

            if (showDebugLogs)
            {
                Debug.Log(
                    $"Tutorial opened: Level {currentLevel}"
                );
            }
        }
        else
        {
            BeginLevel();
        }
    }

    public void StartTutorialLevel()
    {
        if (!sessionActive ||
            currentState != GameState.Tutorial)
        {
            return;
        }

        BeginLevel();
    }

    private void BeginLevel()
    {
        if (!sessionActive)
            return;

        if (playerHealth.IsDead)
        {
            FinishGameOver();
            return;
        }

        scoreManager.SetScoringEnabled(true);

        riftSpawner.StartLevel(
            currentDefinition
        );

        if (riftSpawner.GenerationFailed)
        {
            FailSession(
                "Не удалось запустить генерацию разломов."
            );

            return;
        }

        SetGameplayEnabled(true);

        SetState(GameState.Playing);

        OnLevelStarted?.Invoke(
            currentDefinition
        );

        if (showDebugLogs)
        {
            Debug.Log(
                $"Level {currentLevel} started."
            );
        }
    }

    private void UpdatePlaying()
    {
        if (riftSpawner.GenerationFailed)
        {
            FailSession(
                $"Ошибка генерации на уровне {currentLevel}."
            );

            return;
        }

        sessionTime += Time.deltaTime;
        currentLevelTime += Time.deltaTime;

        bool levelCompleted =
            riftSpawner.GenerationCompleted &&
            !riftSpawner.IsSpawning &&
            riftSpawner.ActiveRiftCount == 0 &&
            riftSpawner.ClosedRiftCount ==
                riftSpawner.PlannedRiftCount &&
            !enemyManager.HasActiveEnemies;

        if (!levelCompleted)
        {
            completionCheckFrames = 0;
            return;
        }

        completionCheckFrames++;

        if (completionCheckFrames >= 2)
        {
            CompleteCurrentLevel();
        }
    }

    private void CompleteCurrentLevel()
    {
        if (currentState != GameState.Playing)
            return;

        if (playerHealth.IsDead)
        {
            FinishGameOver();
            return;
        }

        sessionActive = false;

        SetGameplayEnabled(false);

        scoreManager.RewardLevelCompleted(
            currentDefinition
        );

        scoreManager.SetScoringEnabled(false);

        ClearGameplayObjects();

        if (currentLevel >= levels.Count)
        {
            FinishVictory();
            return;
        }

        checkpointSaved = SaveCurrentProgress();

        continuationBlocked = !checkpointSaved;

        if (!checkpointSaved)
        {
            FailSession(
                "Не удалось сохранить игровой прогресс."
            );

            return;
        }

        SetState(GameState.LevelCompleted);

        OnLevelCompleted?.Invoke(
            currentDefinition
        );

        if (showDebugLogs)
        {
            Debug.Log(
                $"Level {currentLevel} completed."
            );
        }
    }

    private bool SaveCurrentProgress()
    {
        if (saveManager == null ||
            scoreManager == null ||
            playerHealth == null)
        {
            return false;
        }

        if (currentLevel < 1 ||
            currentLevel >= levels.Count ||
            playerHealth.IsDead)
        {
            return false;
        }

        GameSaveData data = new GameSaveData();

        data.lastCompletedLevel = currentLevel;

        data.nextLevel = currentLevel + 1;

        data.playerHealth =
            playerHealth.CurrentHealth;

        data.sessionTime = sessionTime;

        scoreManager.WriteSaveData(data);

        return saveManager.SaveGame(data);
    }

    private bool InvalidateCheckpoint()
    {
        checkpointSaved = false;

        continuationBlocked = true;

        if (saveManager == null)
            return false;

        bool deleted = saveManager.DeleteSave();

        continuationBlocked = !deleted;

        return deleted;
    }

    private void HandlePlayerDeath()
    {
        if (!sessionActive)
            return;

        FinishGameOver();
    }

    private void FinishGameOver()
    {
        sessionActive = false;

        SetGameplayEnabled(false);

        if (scoreManager != null)
            scoreManager.SetScoringEnabled(false);

        bool deleted = InvalidateCheckpoint();

        ClearGameplayObjects();

        if (!deleted)
        {
            lastError =
                "Не удалось удалить сохранение после поражения.";

            Debug.LogError(lastError);
        }

        SetState(GameState.GameOver);

        OnGameOver?.Invoke();

        if (showDebugLogs)
            Debug.Log("GAME OVER");
    }

    private void FinishVictory()
    {
        sessionActive = false;

        SetGameplayEnabled(false);

        if (scoreManager != null)
            scoreManager.SetScoringEnabled(false);

        bool deleted = InvalidateCheckpoint();

        ClearGameplayObjects();

        if (!deleted)
        {
            lastError =
                "Не удалось удалить сохранение после победы.";

            Debug.LogError(lastError);
        }

        SetState(GameState.Victory);

        OnVictory?.Invoke();

        if (showDebugLogs)
            Debug.Log("FINAL VICTORY");
    }

    public void ReturnToMainMenu()
    {
        if (currentState != GameState.LevelCompleted &&
            currentState != GameState.GameOver &&
            currentState != GameState.Victory &&
            currentState != GameState.Settings &&
            currentState != GameState.GenerationFailed)
        {
            return;
        }

        sessionActive = false;

        SetGameplayEnabled(false);

        if (scoreManager != null)
            scoreManager.SetScoringEnabled(false);

        ClearGameplayObjects();

        if (weaponSwitcher != null)
            weaponSwitcher.ClearAvailableWeapons();

        if (saveManager != null &&
            !continuationBlocked)
        {
            saveManager.RefreshSaveStatus();

            checkpointSaved =
                saveManager.HasSavedGame;
        }

        currentLevel = 0;
        currentLevelIndex = -1;

        currentDefinition = null;

        SetState(GameState.MainMenu);
    }

    public void OpenSettings()
    {
        if (currentState != GameState.MainMenu)
            return;

        SetState(GameState.Settings);
    }

    public void CloseSettings()
    {
        if (currentState != GameState.Settings)
            return;

        ReturnToMainMenu();
    }

    public void RestartGame()
    {
        StartNewGame();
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
        sessionActive = false;

        lastError = message;

        SetGameplayEnabled(false);

        if (scoreManager != null)
            scoreManager.SetScoringEnabled(false);

        ClearGameplayObjects();

        SetState(GameState.GenerationFailed);

        OnGenerationFailed?.Invoke(message);

        Debug.LogError(
            $"LevelManager: {message}",
            this
        );
    }

    private void SetGameplayEnabled(bool value)
    {
        if (weaponController != null)
        {
            weaponController.SetGameplayEnabled(value);
        }

        if (weaponSwitcher != null)
        {
            weaponSwitcher.SetGameplayEnabled(value);
        }

        if (riftClosingDevice != null)
        {
            riftClosingDevice.SetGameplayEnabled(value);
        }
    }

    private void ClearGameplayObjects()
    {
        if (riftSpawner != null)
        {
            riftSpawner.StopSpawning();

            riftSpawner.ClearRifts();
        }

        if (enemyManager != null)
        {
            enemyManager.ClearAllEnemies();
        }

        EnemyHealth[] remainingEnemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            );

        foreach (EnemyHealth enemy in remainingEnemies)
        {
            if (enemy == null)
                continue;

            enemy.gameObject.SetActive(false);

            Destroy(enemy.gameObject);
        }

        ClearProjectiles();
    }

    private void ClearProjectiles()
    {
        WeaponProjectile[] projectiles =
            FindObjectsByType<WeaponProjectile>(
                FindObjectsSortMode.None
            );

        foreach (WeaponProjectile projectile
                 in projectiles)
        {
            if (projectile == null)
                continue;

            projectile.gameObject.SetActive(false);

            Destroy(projectile.gameObject);
        }
    }

    private void SetState(GameState newState)
    {
        currentState = newState;

        OnGameStateChanged?.Invoke(
            currentState
        );

        if (showDebugLogs)
        {
            Debug.Log(
                $"Game state: {currentState}"
            );
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnPlayerDied -=
                HandlePlayerDeath;
        }

        if (Instance == this)
            Instance = null;
    }
}