using UnityEngine;

public class UIRayController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private GameObject uiRayInteractor;

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs = false;

    private LevelManager subscribedManager;

    public bool IsUIRayActive =>
        uiRayInteractor != null &&
        uiRayInteractor.activeInHierarchy;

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
            levelManager = LevelManager.Instance;

        if (levelManager == null)
        {
            SetRayActive(false);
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
        SetRayActive(state is GameState.MainMenu or GameState.Settings or GameState.Tutorial
            or GameState.LevelCompleted or GameState.GameOver or GameState.Victory
            or GameState.GenerationFailed);
    }

    private void SetRayActive(bool value)
    {
        if (uiRayInteractor == null)
            return;

        if (uiRayInteractor.activeSelf == value)
            return;

        uiRayInteractor.SetActive(value);

        if (showDebugLogs)
        {
            Debug.Log(
                $"UI Ray Active: {value}"
            );
        }
    }

    private void OnDisable()
    {
        if (subscribedManager != null)
        {
            subscribedManager.OnGameStateChanged -=
                HandleGameStateChanged;
        }

        subscribedManager = null;

        SetRayActive(false);
    }
}