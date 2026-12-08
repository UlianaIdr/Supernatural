using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RiftClosingUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RiftClosingDevice closingDevice;
    [SerializeField] private GameObject closingCanvas;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Transform playerCamera;

    [Header("UI Settings")]
    [SerializeField] private bool facePlayer = true;

    private void Start()
    {
        closingCanvas.SetActive(false);

        progressSlider.minValue = 0f;
        progressSlider.maxValue = 1f;
        progressSlider.value = 0f;
    }

    private void LateUpdate()
    {
        bool isClosing = closingDevice.IsClosing;

        closingCanvas.SetActive(isClosing);

        if (!isClosing)
        {
            progressSlider.value = 0f;
            return;
        }

        float progress = closingDevice.ClosingProgress;

        progressSlider.value = progress;

        int percent = Mathf.RoundToInt(progress * 100f);

        progressText.text = "разлом закрыт на " + percent + "%";

        if (facePlayer && playerCamera != null)
        {
            Vector3 direction =
                closingCanvas.transform.position -
                playerCamera.position;

            if (direction.sqrMagnitude > 0.0001f)
            {
                closingCanvas.transform.rotation =
                    Quaternion.LookRotation(
                        direction,
                        playerCamera.up
                    );
            }
        }
    }

    private void OnDisable()
    {
        if (closingCanvas != null)
            closingCanvas.SetActive(false);
    }
}