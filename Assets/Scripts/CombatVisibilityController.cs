using UnityEngine;

public class CombatVisibilityController : MonoBehaviour
{
    [Header("Manager Reference")]
    [SerializeField] private LevelManager levelManager;

    [Header("Combat Objects")]
    [SerializeField] private GameObject weaponHolder;
    [SerializeField] private GameObject closingDeviceVisual;

    [Header("Combat UI")]
    [SerializeField] private GameObject healthCanvas;

    [Header("Visibility Settings")]
    [SerializeField] private bool hideHealthOutsideCombat = true;

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs = true;

    private LevelManager subscribedManager;

    private void Awake()
    {
        SetCombatVisibility(false);
    }

    private void OnEnable()
    {
        ConnectToManager();
    }

    private void Start()
    {
        ConnectToManager();
    }

    private void ConnectToManager()
    {
        if (levelManager == null)
        {
            levelManager = LevelManager.Instance;
        }

        if (levelManager == null)
        {
            SetCombatVisibility(false);
            return;
        }

        if (subscribedManager != levelManager)
        {
            if (subscribedManager != null)
            {
                subscribedManager.OnGameStateChanged -=
                    HandleGameStateChanged;
            }

            subscribedManager = levelManager;

            subscribedManager.OnGameStateChanged +=
                HandleGameStateChanged;
        }

        HandleGameStateChanged(
            levelManager.CurrentState
        );
    }

    private void HandleGameStateChanged(GameState state)
    {
        bool isCombat = state == GameState.Playing;

        SetCombatVisibility(isCombat);
    }

    private void SetCombatVisibility(bool visible)
    {
        SetObjectActive(weaponHolder, visible);

        SetObjectActive(closingDeviceVisual, visible);

        if (hideHealthOutsideCombat)
        {
            SetObjectActive(healthCanvas, visible);
        }
        else
        {
            SetObjectActive(healthCanvas, true);
        }

        if (showDebugLogs)
        {
            Debug.Log(
                $"Combat Objects Visible: {visible}"
            );
        }
    }

    private void SetObjectActive(
        GameObject target,
        bool value)
    {
        if (target == null)
            return;

        if (target.activeSelf == value)
            return;

        target.SetActive(value);
    }

    private void OnDisable()
    {
        if (subscribedManager != null)
        {
            subscribedManager.OnGameStateChanged -=
                HandleGameStateChanged;
        }

        subscribedManager = null;

        SetCombatVisibility(false);
    }
}