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
        bool shouldEnableRay = false;

        switch (state)
        {
            case GameState.MainMenu:
            case GameState.Settings:
            case GameState.Tutorial:
            case GameState.LevelCompleted:
            case GameState.GameOver:
            case GameState.Victory:
            case GameState.GenerationFailed:

                shouldEnableRay = true;

                break;

            case GameState.WaitingForSurfaces:
            case GameState.Playing:

                shouldEnableRay = false;

                break;
        }

        SetRayActive(shouldEnableRay);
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