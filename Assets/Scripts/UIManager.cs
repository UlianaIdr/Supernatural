using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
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
    [SerializeField, Min(0.5f)] private float menuDistance = 1.5f;

    [SerializeField] private float verticalOffset = -0.05f;

    [Header("Save Status Colors")]
    [SerializeField] private Color saveAvailableColor = new Color32(134, 239, 172, 255);

    [SerializeField] private Color noSaveColor = new Color32(100, 116, 139, 255);

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs;

    private Coroutine positionCoroutine;
    private bool isInitialized;

    public Canvas ActiveCanvas { get; private set; }
    public bool IsMenuVisible => ActiveCanvas != null && ActiveCanvas.gameObject.activeInHierarchy;

    private void Awake() => HideAllCanvases();

    private void Start()
    {
        if (levelManager == null)
            levelManager = LevelManager.Instance;
        if (saveManager == null)
            saveManager = SaveManager.Instance;
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;

        if (levelManager == null)
        {
            Debug.LogError("UIManager: LevelManager is missing.", this);
            return;
        }

        SetButtonListeners(true);
        levelManager.OnGameStateChanged += HandleGameStateChanged;
        if (saveManager != null)
            saveManager.OnSaveAvailabilityChanged += HandleSaveAvailabilityChanged;

        isInitialized = true;
        HandleGameStateChanged(levelManager.CurrentState);
    }

    private void OnDestroy()
    {
        if (!isInitialized)
            return;

        if (levelManager != null)
        {
            SetButtonListeners(false);
            levelManager.OnGameStateChanged -= HandleGameStateChanged;
        }
        if (saveManager != null)
            saveManager.OnSaveAvailabilityChanged -= HandleSaveAvailabilityChanged;
    }

    private void SetButtonListeners(bool subscribe)
    {
        void Bind(Button button, UnityAction handler)
        {
            if (button == null)
                return;

            if (subscribe)
                button.onClick.AddListener(handler);
            else
                button.onClick.RemoveListener(handler);
        }

        Bind(newGameButton, levelManager.StartNewGame);
        Bind(continueButton, levelManager.ContinueGame);
        Bind(settingsButton, HandleSettingsButton);
        Bind(exitButton, levelManager.QuitGame);
        Bind(settingsBackButton, levelManager.CloseSettings);
        Bind(startLevelButton, levelManager.StartTutorialLevel);
        Bind(victoryContinueButton, levelManager.ContinueGame);
        Bind(victoryMainMenuButton, levelManager.ReturnToMainMenu);
        Bind(defeatRestartButton, levelManager.RestartGame);
        Bind(defeatMainMenuButton, levelManager.ReturnToMainMenu);
        Bind(finalRestartButton, levelManager.RestartGame);
        Bind(finalMainMenuButton, levelManager.ReturnToMainMenu);
        Bind(errorMainMenuButton, levelManager.ReturnToMainMenu);
    }

    private void HandleSettingsButton()
    {
        if (settingsCanvas == null)
        {
            Debug.LogWarning("SettingsCanvas has not been created yet.");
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
                SetText(defeatTitleText, "ПОРАЖЕНИЕ");
                ShowCanvas(defeatCanvas);
                break;
            case GameState.Victory:
                SetText(finalVictoryTitleText, "ВЫ ПРОШЛИ ИГРУ");
                ShowCanvas(finalVictoryCanvas);
                break;
            case GameState.GenerationFailed:
                string message = levelManager != null ? levelManager.LastError : null;
                SetText(errorMessageText, string.IsNullOrEmpty(message) ? "Произошла неизвестная ошибка." : message);
                ShowCanvas(errorCanvas);
                break;
        }

        if (showDebugLogs)
            Debug.Log($"UI state: {state}");
    }

    private void HandleSaveAvailabilityChanged(bool value)
    {
        RefreshMainMenu();
        if (levelManager != null && levelManager.CurrentState == GameState.LevelCompleted)
            RefreshLevelVictory();
    }

    private void RefreshMainMenu()
    {
        bool canContinue = levelManager != null && levelManager.CanContinueGame;
        if (continueButton != null)
            continueButton.interactable = canContinue;

        if (saveStatusText != null)
        {
            saveStatusText.text = canContinue ? "Сохранённая игра найдена" : "Нет сохранённой игры";
            saveStatusText.color = canContinue ? saveAvailableColor : noSaveColor;
        }
    }

    private void RefreshLevelVictory()
    {
        SetText(victoryTitleText, "ПОБЕДА");
        if (victoryContinueButton != null)
            victoryContinueButton.interactable = levelManager != null && levelManager.CanContinueGame;
    }

    private void RefreshTutorial()
    {
        if (levelManager == null)
            return;

        int level = levelManager.CurrentLevel;
        SetText(tutorialLevelText, $"ОБУЧЕНИЕ — УРОВЕНЬ {level}");
        switch (level)
        {
            case 1:
                SetTutorial(
                    title: "ПАУКИ",
                    description: "Пауки появляются из разломов на полу. Они передвигаются по поверхности " +
                        "пола, преследуют игрока и атакуют на близком расстоянии.",
                    weapon: "Подходящее оружие: святая вода.",
                    attack: "Направь оружие на паука и нажми правый Trigger, чтобы атаковать.",
                    portal: "Направь луч устройства в левой руке на разлом и удерживай левый Trigger " +
                        "до достижения 100%.",
                    enemySprite: spiderSprite,
                    weaponSprite: holyWaterSprite);
                break;

            case 2:
                SetTutorial(
                    title: "ЛЕТУЧИЕ МЫШИ",
                    description: "Летучие мыши появляются из разломов на потолке. Они способны летать, " +
                        "изменять высоту и преследовать игрока.",
                    weapon: "Подходящее оружие: пистолет с серебряными пулями.",
                    attack: "Наведи пистолет на летучую мышь и нажми правый Trigger для выстрела.",
                    portal: "Направь луч устройства в левой руке на потолочный разлом и удерживай " +
                        "левый Trigger до достижения 100%.",
                    enemySprite: flyingBatSprite,
                    weaponSprite: pistolSprite);
                break;

            case 3:
                SetTutorial(
                    title: "ПРИЗРАКИ",
                    description: "Призраки появляются из настенных разломов. Они быстро перемещаются по " +
                        "воздуху и меняют прозрачность. Серебряные пули не наносят им урон.",
                    weapon: "Подходящее оружие: крест.",
                    attack: "Направь крест на призрака и удерживай правый Trigger, чтобы непрерывно " +
                        "наносить урон.",
                    portal: "Направь луч устройства в левой руке на разлом в стене и удерживай левый " +
                        "Trigger до достижения 100%.",
                    enemySprite: ghostSprite,
                    weaponSprite: crossSprite);
                break;

            case 4:
                SetTutorial(
                    title: "ДЕМОНЫ",
                    description: "Демоны появляются из настенных разломов и передвигаются по полу. Они " +
                        "медленные, но обладают большим запасом здоровья и наносят значительный урон.",
                    weapon: "Подходящее оружие: святой огонь.",
                    attack: "Направь святой огонь на демона и удерживай правый Trigger, чтобы " +
                        "непрерывно атаковать.",
                    portal: "Направь луч устройства в левой руке на настенный разлом и удерживай левый " +
                        "Trigger до достижения 100%.",
                    enemySprite: demonSprite,
                    weaponSprite: holyFireSprite);
                break;

            case 5:
                SetTutorial(
                    title: "ПЕРЕКЛЮЧЕНИЕ ОРУЖИЯ",
                    description: "Теперь тебе доступны все четыре вида оружия. На следующих уровнях могут " +
                        "появляться разные типы противников одновременно.",
                    weapon: "Святая вода — пауки.\nПистолет — летучие мыши.\nКрест — призраки.\nСвятой " +
                        "огонь — демоны.",
                    attack: "Кнопка A — следующее оружие.\nКнопка B — предыдущее оружие.\nПравый " +
                        "Trigger — атака.",
                    portal: "Для прохождения уровня закрой все разломы и уничтожь всех оставшихся противников.",
                    enemySprite: null,
                    weaponSprite: allWeaponsSprite);
                break;

            default:
                SetTutorial(
                    title: "ПОДГОТОВКА К УРОВНЮ",
                    description: "Уничтожь всех противников и закрой все разломы.",
                    weapon: string.Empty,
                    attack: string.Empty,
                    portal: string.Empty,
                    enemySprite: null,
                    weaponSprite: null);
                break;
        }
    }

    private void SetTutorial(string title, string description, string weapon, string attack,
        string portal, Sprite enemySprite, Sprite weaponSprite)
    {
        SetText(tutorialTitleText, title);
        SetText(tutorialDescriptionText, description);
        SetText(tutorialWeaponText, weapon);
        SetText(tutorialAttackText, attack);
        SetText(tutorialPortalText, portal);
        SetImage(tutorialEnemyImage, enemySprite);
        SetImage(tutorialWeaponImage, weaponSprite);
    }

    private static void SetText(TMP_Text target, string value)
    {
        if (target != null)
            target.text = value;
    }

    private static void SetImage(Image target, Sprite sprite)
    {
        if (target == null)
            return;

        target.sprite = sprite;
        target.gameObject.SetActive(sprite != null);
    }

    private void ShowCanvas(Canvas canvas)
    {
        if (canvas == null)
        {
            if (showDebugLogs)
                Debug.LogWarning("UIManager: Requested Canvas has not been assigned.");
            return;
        }

        ActiveCanvas = canvas;
        RecenterActiveCanvas();
        canvas.enabled = true;
        canvas.gameObject.SetActive(true);
        positionCoroutine = StartCoroutine(PositionAfterTracking(canvas));
    }

    private IEnumerator PositionAfterTracking(Canvas canvas)
    {
        yield return null;
        if (ActiveCanvas == canvas)
            RecenterActiveCanvas();

        positionCoroutine = null;
    }

    public void RecenterActiveCanvas()
    {
        if (ActiveCanvas == null || playerCamera == null)
            return;

        Vector3 forward = playerCamera.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.0001f)
            forward = Vector3.forward;

        forward.Normalize();
        Vector3 position = playerCamera.position + forward * menuDistance + Vector3.up * verticalOffset;
        ActiveCanvas.transform.SetPositionAndRotation(position, Quaternion.LookRotation(forward, Vector3.up));
    }

    private void HideAllCanvases()
    {
        if (positionCoroutine != null)
        {
            StopCoroutine(positionCoroutine);
            positionCoroutine = null;
        }

        Hide(mainMenuCanvas);
        Hide(settingsCanvas);
        Hide(tutorialCanvas);
        Hide(levelVictoryCanvas);
        Hide(defeatCanvas);
        Hide(finalVictoryCanvas);
        Hide(errorCanvas);
        ActiveCanvas = null;
    }

    private static void Hide(Canvas canvas)
    {
        if (canvas != null)
            canvas.gameObject.SetActive(false);
    }
}
