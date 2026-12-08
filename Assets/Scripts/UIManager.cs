using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("Manager References")]
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private SaveManager saveManager;

    [Header("Camera Reference")]
    [SerializeField] private Transform playerCamera;

    [Header("Menu Canvases")]
    [SerializeField] private Canvas mainMenuCanvas;
    [SerializeField] private Canvas settingsCanvas;
    [SerializeField] private Canvas tutorialCanvas;
    [SerializeField] private Canvas levelVictoryCanvas;
    [SerializeField] private Canvas defeatCanvas;
    [SerializeField] private Canvas finalVictoryCanvas;
    [SerializeField] private Canvas errorCanvas;

    [Header("Main Menu Buttons")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button exitButton;

    [Header("Main Menu Text")]
    [SerializeField] private TMP_Text saveStatusText;

    [Header("Settings Menu Buttons")]
    [SerializeField] private Button settingsBackButton;

    [Header("Tutorial Buttons")]
    [SerializeField] private Button startLevelButton;

    [Header("Tutorial Text")]
    [SerializeField] private TMP_Text tutorialLevelText;
    [SerializeField] private TMP_Text tutorialTitleText;
    [SerializeField] private TMP_Text tutorialDescriptionText;
    [SerializeField] private TMP_Text tutorialWeaponText;
    [SerializeField] private TMP_Text tutorialAttackText;
    [SerializeField] private TMP_Text tutorialPortalText;

    [Header("Tutorial Images")]
    [SerializeField] private Image tutorialEnemyImage;
    [SerializeField] private Image tutorialWeaponImage;

    [Header("Enemy Sprites")]
    [SerializeField] private Sprite spiderSprite;
    [SerializeField] private Sprite flyingBatSprite;
    [SerializeField] private Sprite ghostSprite;
    [SerializeField] private Sprite demonSprite;

    [Header("Weapon Sprites")]
    [SerializeField] private Sprite holyWaterSprite;
    [SerializeField] private Sprite pistolSprite;
    [SerializeField] private Sprite crossSprite;
    [SerializeField] private Sprite holyFireSprite;
    [SerializeField] private Sprite allWeaponsSprite;

    [Header("Level Victory Buttons")]
    [SerializeField] private Button victoryContinueButton;
    [SerializeField] private Button victoryMainMenuButton;

    [Header("Level Victory Text")]
    [SerializeField] private TMP_Text victoryTitleText;

    [Header("Defeat Buttons")]
    [SerializeField] private Button defeatRestartButton;
    [SerializeField] private Button defeatMainMenuButton;

    [Header("Defeat Text")]
    [SerializeField] private TMP_Text defeatTitleText;

    [Header("Final Victory Buttons")]
    [SerializeField] private Button finalRestartButton;
    [SerializeField] private Button finalMainMenuButton;

    [Header("Final Victory Text")]
    [SerializeField] private TMP_Text finalVictoryTitleText;

    [Header("Error Screen")]
    [SerializeField] private TMP_Text errorMessageText;
    [SerializeField] private Button errorMainMenuButton;

    [Header("Menu Position")]
    [SerializeField, Min(0.5f)]
    private float menuDistance = 1.5f;

    [SerializeField]
    private float verticalOffset = -0.05f;

    [Header("Save Status Colors")]
    [SerializeField]
    private Color saveAvailableColor =
        new Color32(134, 239, 172, 255);

    [SerializeField]
    private Color noSaveColor =
        new Color32(100, 116, 139, 255);

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs = false;

    private Canvas activeCanvas;
    private Coroutine positionCoroutine;

    private bool isInitialized;

    public Canvas ActiveCanvas => activeCanvas;

    public bool IsMenuVisible =>
        activeCanvas != null &&
        activeCanvas.gameObject.activeInHierarchy;

    private void Awake()
    {
        HideAllCanvases();
    }

    private void Start()
    {
        FindReferences();

        if (levelManager == null)
        {
            Debug.LogError(
                "UIManager: LevelManager is missing.",
                this
            );

            return;
        }

        BindAllButtons();

        levelManager.OnGameStateChanged +=
            HandleGameStateChanged;

        if (saveManager != null)
        {
            saveManager.OnSaveAvailabilityChanged +=
                HandleSaveAvailabilityChanged;
        }

        isInitialized = true;

        HandleGameStateChanged(
            levelManager.CurrentState
        );
    }

    private void FindReferences()
    {
        if (levelManager == null)
        {
            levelManager = LevelManager.Instance;
        }

        if (saveManager == null)
        {
            saveManager = SaveManager.Instance;
        }

        if (playerCamera == null && Camera.main != null)
        {
            playerCamera = Camera.main.transform;
        }
    }

    private void BindAllButtons()
    {
        BindMainMenuButtons();
        BindSettingsButtons();
        BindTutorialButtons();
        BindLevelVictoryButtons();
        BindDefeatButtons();
        BindFinalVictoryButtons();
        BindErrorButtons();
    }

    private void BindMainMenuButtons()
    {
        if (newGameButton != null)
        {
            newGameButton.onClick.AddListener(
                levelManager.StartNewGame
            );
        }

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(
                levelManager.ContinueGame
            );
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(
                HandleSettingsButton
            );
        }

        if (exitButton != null)
        {
            exitButton.onClick.AddListener(
                levelManager.QuitGame
            );
        }
    }

    private void BindSettingsButtons()
    {
        if (settingsBackButton != null)
        {
            settingsBackButton.onClick.AddListener(
                levelManager.CloseSettings
            );
        }
    }

    private void BindTutorialButtons()
    {
        if (startLevelButton != null)
        {
            startLevelButton.onClick.AddListener(
                levelManager.StartTutorialLevel
            );
        }
    }

    private void BindLevelVictoryButtons()
    {
        if (victoryContinueButton != null)
        {
            victoryContinueButton.onClick.AddListener(
                levelManager.ContinueGame
            );
        }

        if (victoryMainMenuButton != null)
        {
            victoryMainMenuButton.onClick.AddListener(
                levelManager.ReturnToMainMenu
            );
        }
    }

    private void BindDefeatButtons()
    {
        if (defeatRestartButton != null)
        {
            defeatRestartButton.onClick.AddListener(
                levelManager.RestartGame
            );
        }

        if (defeatMainMenuButton != null)
        {
            defeatMainMenuButton.onClick.AddListener(
                levelManager.ReturnToMainMenu
            );
        }
    }

    private void BindFinalVictoryButtons()
    {
        if (finalRestartButton != null)
        {
            finalRestartButton.onClick.AddListener(
                levelManager.RestartGame
            );
        }

        if (finalMainMenuButton != null)
        {
            finalMainMenuButton.onClick.AddListener(
                levelManager.ReturnToMainMenu
            );
        }
    }

    private void BindErrorButtons()
    {
        if (errorMainMenuButton != null)
        {
            errorMainMenuButton.onClick.AddListener(
                levelManager.ReturnToMainMenu
            );
        }
    }

    private void HandleSettingsButton()
    {
        if (settingsCanvas == null)
        {
            Debug.LogWarning(
                "SettingsCanvas has not been created yet."
            );

            return;
        }

        levelManager.OpenSettings();
    }

    private void HandleGameStateChanged(GameState state)
    {
        HideAllCanvases();

        switch (state)
        {
            case GameState.MainMenu:

                RefreshMainMenu();
                ShowCanvas(mainMenuCanvas);

                break;

            case GameState.Settings:

                ShowCanvas(settingsCanvas);

                break;

            case GameState.Tutorial:

                RefreshTutorial();
                ShowCanvas(tutorialCanvas);

                break;

            case GameState.LevelCompleted:

                RefreshLevelVictory();
                ShowCanvas(levelVictoryCanvas);

                break;

            case GameState.GameOver:

                RefreshDefeat();
                ShowCanvas(defeatCanvas);

                break;

            case GameState.Victory:

                RefreshFinalVictory();
                ShowCanvas(finalVictoryCanvas);

                break;

            case GameState.GenerationFailed:

                RefreshErrorScreen();
                ShowCanvas(errorCanvas);

                break;

            case GameState.WaitingForSurfaces:

                break;

            case GameState.Playing:

                break;
        }

        if (showDebugLogs)
        {
            Debug.Log($"UI state: {state}");
        }
    }

    private void HandleSaveAvailabilityChanged(bool value)
    {
        RefreshMainMenu();

        if (levelManager != null &&
            levelManager.CurrentState == GameState.LevelCompleted)
        {
            RefreshLevelVictory();
        }
    }

    private void RefreshMainMenu()
    {
        bool canContinue =
            levelManager != null &&
            levelManager.CanContinueGame;

        if (continueButton != null)
        {
            continueButton.interactable = canContinue;
        }

        if (saveStatusText != null)
        {
            saveStatusText.text = canContinue
                ? "Сохранённая игра найдена"
                : "Нет сохранённой игры";

            saveStatusText.color = canContinue
                ? saveAvailableColor
                : noSaveColor;
        }
    }

    private void RefreshTutorial()
    {
        if (levelManager == null)
            return;

        int level = levelManager.CurrentLevel;

        SetText(
            tutorialLevelText,
            $"ОБУЧЕНИЕ — УРОВЕНЬ {level}"
        );

        switch (level)
        {
            case 1:

                ShowSpiderTutorial();

                break;

            case 2:

                ShowFlyingBatTutorial();

                break;

            case 3:

                ShowGhostTutorial();

                break;

            case 4:

                ShowDemonTutorial();

                break;

            case 5:

                ShowWeaponSwitchingTutorial();

                break;

            default:

                ShowDefaultTutorial();

                break;
        }
    }

    private void ShowSpiderTutorial()
    {
        SetText(
            tutorialTitleText,
            "ПАУКИ"
        );

        SetText(
            tutorialDescriptionText,
            "Пауки появляются из разломов на полу. " +
            "Они передвигаются по поверхности пола, " +
            "преследуют игрока и атакуют на близком расстоянии."
        );

        SetText(
            tutorialWeaponText,
            "Подходящее оружие: святая вода."
        );

        SetText(
            tutorialAttackText,
            "Направь оружие на паука и нажми " +
            "правый Trigger, чтобы атаковать."
        );

        SetText(
            tutorialPortalText,
            "Направь луч устройства в левой руке " +
            "на разлом и удерживай левый Trigger " +
            "до достижения 100%."
        );

        SetImage(
            tutorialEnemyImage,
            spiderSprite
        );

        SetImage(
            tutorialWeaponImage,
            holyWaterSprite
        );
    }

    private void ShowFlyingBatTutorial()
    {
        SetText(
            tutorialTitleText,
            "ЛЕТУЧИЕ МЫШИ"
        );

        SetText(
            tutorialDescriptionText,
            "Летучие мыши появляются из разломов " +
            "на потолке. Они способны летать, " +
            "изменять высоту и преследовать игрока."
        );

        SetText(
            tutorialWeaponText,
            "Подходящее оружие: пистолет " +
            "с серебряными пулями."
        );

        SetText(
            tutorialAttackText,
            "Наведи пистолет на летучую мышь " +
            "и нажми правый Trigger для выстрела."
        );

        SetText(
            tutorialPortalText,
            "Направь луч устройства в левой руке " +
            "на потолочный разлом и удерживай " +
            "левый Trigger до достижения 100%."
        );

        SetImage(
            tutorialEnemyImage,
            flyingBatSprite
        );

        SetImage(
            tutorialWeaponImage,
            pistolSprite
        );
    }

    private void ShowGhostTutorial()
    {
        SetText(
            tutorialTitleText,
            "ПРИЗРАКИ"
        );

        SetText(
            tutorialDescriptionText,
            "Призраки появляются из настенных разломов. " +
            "Они быстро перемещаются по воздуху " +
            "и меняют прозрачность. " +
            "Серебряные пули не наносят им урон."
        );

        SetText(
            tutorialWeaponText,
            "Подходящее оружие: крест."
        );

        SetText(
            tutorialAttackText,
            "Направь крест на призрака и удерживай " +
            "правый Trigger, чтобы непрерывно " +
            "наносить урон."
        );

        SetText(
            tutorialPortalText,
            "Направь луч устройства в левой руке " +
            "на разлом в стене и удерживай " +
            "левый Trigger до достижения 100%."
        );

        SetImage(
            tutorialEnemyImage,
            ghostSprite
        );

        SetImage(
            tutorialWeaponImage,
            crossSprite
        );
    }

    private void ShowDemonTutorial()
    {
        SetText(
            tutorialTitleText,
            "ДЕМОНЫ"
        );

        SetText(
            tutorialDescriptionText,
            "Демоны появляются из настенных разломов " +
            "и передвигаются по полу. Они медленные, " +
            "но обладают большим запасом здоровья " +
            "и наносят значительный урон."
        );

        SetText(
            tutorialWeaponText,
            "Подходящее оружие: святой огонь."
        );

        SetText(
            tutorialAttackText,
            "Направь святой огонь на демона " +
            "и удерживай правый Trigger, " +
            "чтобы непрерывно атаковать."
        );

        SetText(
            tutorialPortalText,
            "Направь луч устройства в левой руке " +
            "на настенный разлом и удерживай " +
            "левый Trigger до достижения 100%."
        );

        SetImage(
            tutorialEnemyImage,
            demonSprite
        );

        SetImage(
            tutorialWeaponImage,
            holyFireSprite
        );
    }

    private void ShowWeaponSwitchingTutorial()
    {
        SetText(
            tutorialTitleText,
            "ПЕРЕКЛЮЧЕНИЕ ОРУЖИЯ"
        );

        SetText(
            tutorialDescriptionText,
            "Теперь тебе доступны все четыре вида оружия. " +
            "На следующих уровнях могут появляться " +
            "разные типы противников одновременно."
        );

        SetText(
            tutorialWeaponText,
            "Святая вода — пауки.\n" +
            "Пистолет — летучие мыши.\n" +
            "Крест — призраки.\n" +
            "Святой огонь — демоны."
        );

        SetText(
            tutorialAttackText,
            "Кнопка A — следующее оружие.\n" +
            "Кнопка B — предыдущее оружие.\n" +
            "Правый Trigger — атака."
        );

        SetText(
            tutorialPortalText,
            "Для прохождения уровня закрой все разломы " +
            "и уничтожь всех оставшихся противников."
        );

        SetImage(
            tutorialEnemyImage,
            null
        );

        SetImage(
            tutorialWeaponImage,
            allWeaponsSprite
        );
    }

    private void ShowDefaultTutorial()
    {
        SetText(
            tutorialTitleText,
            "ПОДГОТОВКА К УРОВНЮ"
        );

        SetText(
            tutorialDescriptionText,
            "Уничтожь всех противников " +
            "и закрой все разломы."
        );

        SetText(
            tutorialWeaponText,
            string.Empty
        );

        SetText(
            tutorialAttackText,
            string.Empty
        );

        SetText(
            tutorialPortalText,
            string.Empty
        );

        SetImage(
            tutorialEnemyImage,
            null
        );

        SetImage(
            tutorialWeaponImage,
            null
        );
    }

    private void RefreshLevelVictory()
    {
        SetText(
            victoryTitleText,
            "ПОБЕДА"
        );

        if (victoryContinueButton != null)
        {
            victoryContinueButton.interactable =
                levelManager != null &&
                levelManager.CanContinueGame;
        }
    }

    private void RefreshDefeat()
    {
        SetText(
            defeatTitleText,
            "ПОРАЖЕНИЕ"
        );
    }

    private void RefreshFinalVictory()
    {
        SetText(
            finalVictoryTitleText,
            "ВЫ ПРОШЛИ ИГРУ"
        );
    }

    private void RefreshErrorScreen()
    {
        string message =
            levelManager != null &&
            !string.IsNullOrEmpty(levelManager.LastError)
            ? levelManager.LastError
            : "Произошла неизвестная ошибка.";

        SetText(
            errorMessageText,
            message
        );
    }

    private void SetText(
        TMP_Text target,
        string value)
    {
        if (target == null)
            return;

        target.text = value;
    }

    private void SetImage(
        Image target,
        Sprite sprite)
    {
        if (target == null)
            return;

        target.sprite = sprite;

        target.gameObject.SetActive(
            sprite != null
        );
    }

    private void ShowCanvas(Canvas canvas)
    {
        if (canvas == null)
        {
            if (showDebugLogs)
            {
                Debug.LogWarning(
                    "UIManager: Requested Canvas " +
                    "has not been assigned."
                );
            }

            return;
        }

        activeCanvas = canvas;

        PositionCanvas(canvas);

        canvas.enabled = true;
        canvas.gameObject.SetActive(true);

        if (positionCoroutine != null)
        {
            StopCoroutine(positionCoroutine);
        }

        positionCoroutine = StartCoroutine(
            PositionAfterTracking(canvas)
        );
    }

    private IEnumerator PositionAfterTracking(Canvas canvas)
    {
        yield return null;

        if (activeCanvas == canvas)
        {
            PositionCanvas(canvas);
        }

        positionCoroutine = null;
    }

    private void PositionCanvas(Canvas canvas)
    {
        if (canvas == null || playerCamera == null)
            return;

        Vector3 forward = playerCamera.forward;

        forward.y = 0f;

        if (forward.sqrMagnitude < 0.0001f)
        {
            forward = Vector3.forward;
        }

        forward.Normalize();

        Vector3 targetPosition =
            playerCamera.position +
            forward * menuDistance +
            Vector3.up * verticalOffset;

        canvas.transform.position = targetPosition;

        canvas.transform.rotation =
            Quaternion.LookRotation(
                forward,
                Vector3.up
            );
    }

    public void RecenterActiveCanvas()
    {
        if (activeCanvas != null)
        {
            PositionCanvas(activeCanvas);
        }
    }

    private void HideAllCanvases()
    {
        if (positionCoroutine != null)
        {
            StopCoroutine(positionCoroutine);

            positionCoroutine = null;
        }

        SetCanvasActive(mainMenuCanvas, false);
        SetCanvasActive(settingsCanvas, false);
        SetCanvasActive(tutorialCanvas, false);
        SetCanvasActive(levelVictoryCanvas, false);
        SetCanvasActive(defeatCanvas, false);
        SetCanvasActive(finalVictoryCanvas, false);
        SetCanvasActive(errorCanvas, false);

        activeCanvas = null;
    }

    private void SetCanvasActive(
        Canvas canvas,
        bool value)
    {
        if (canvas != null)
        {
            canvas.gameObject.SetActive(value);
        }
    }

    private void UnbindAllButtons()
    {
        if (levelManager == null)
            return;

        if (newGameButton != null)
        {
            newGameButton.onClick.RemoveListener(
                levelManager.StartNewGame
            );
        }

        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(
                levelManager.ContinueGame
            );
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveListener(
                HandleSettingsButton
            );
        }

        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(
                levelManager.QuitGame
            );
        }

        if (settingsBackButton != null)
        {
            settingsBackButton.onClick.RemoveListener(
                levelManager.CloseSettings
            );
        }

        if (startLevelButton != null)
        {
            startLevelButton.onClick.RemoveListener(
                levelManager.StartTutorialLevel
            );
        }

        if (victoryContinueButton != null)
        {
            victoryContinueButton.onClick.RemoveListener(
                levelManager.ContinueGame
            );
        }

        if (victoryMainMenuButton != null)
        {
            victoryMainMenuButton.onClick.RemoveListener(
                levelManager.ReturnToMainMenu
            );
        }

        if (defeatRestartButton != null)
        {
            defeatRestartButton.onClick.RemoveListener(
                levelManager.RestartGame
            );
        }

        if (defeatMainMenuButton != null)
        {
            defeatMainMenuButton.onClick.RemoveListener(
                levelManager.ReturnToMainMenu
            );
        }

        if (finalRestartButton != null)
        {
            finalRestartButton.onClick.RemoveListener(
                levelManager.RestartGame
            );
        }

        if (finalMainMenuButton != null)
        {
            finalMainMenuButton.onClick.RemoveListener(
                levelManager.ReturnToMainMenu
            );
        }

        if (errorMainMenuButton != null)
        {
            errorMainMenuButton.onClick.RemoveListener(
                levelManager.ReturnToMainMenu
            );
        }
    }

    private void OnDestroy()
    {
        if (!isInitialized)
            return;

        UnbindAllButtons();

        if (levelManager != null)
        {
            levelManager.OnGameStateChanged -=
                HandleGameStateChanged;
        }

        if (saveManager != null)
        {
            saveManager.OnSaveAvailabilityChanged -=
                HandleSaveAvailabilityChanged;
        }
    }
}