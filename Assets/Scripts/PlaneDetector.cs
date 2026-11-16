
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PlaneDetector : MonoBehaviour
{
    [SerializeField]
    private ARPlaneManager planeManager;

    private void OnEnable()
    {
        if (planeManager != null)
        {
            planeManager.trackablesChanged.AddListener(OnPlanesChanged);
        }
    }

    private void OnDisable()
    {
        if (planeManager != null)
        {
            planeManager.trackablesChanged.RemoveListener(OnPlanesChanged);
        }
    }

    private void OnPlanesChanged(
        ARTrackablesChangedEventArgs<ARPlane> changes)
    {
        foreach (ARPlane plane in changes.added)
        {
            Debug.Log(
                "Обнаружена поверхность: " +
                plane.alignment +
                ", размер: " +
                plane.size
            );
        }

        foreach (var item in changes.removed)
        {
            Debug.Log("Поверхность удалена: " + item.Key);
        }

        Debug.Log(
            "Всего обнаружено поверхностей: " +
            planeManager.trackables.count
        );
    }
}
