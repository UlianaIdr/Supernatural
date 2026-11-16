
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.XR.ARFoundation;

public class ScenePermissionManager : MonoBehaviour
{
    private const string ScenePermission =
        "com.oculus.permission.USE_SCENE";

    [SerializeField]
    private ARPlaneManager planeManager;

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (Permission.HasUserAuthorizedPermission(ScenePermission))
        {
            EnablePlaneDetection();
        }
        else
        {
            PermissionCallbacks callbacks = new PermissionCallbacks();

            callbacks.PermissionGranted += OnPermissionGranted;
            callbacks.PermissionDenied += OnPermissionDenied;

            Debug.Log("«апрашиваем разрешение на доступ к данным комнаты...");

            Permission.RequestUserPermission(ScenePermission, callbacks);
        }
#else
        Debug.Log("«апрос разрешени€ выполн€етс€ только на Android.");
#endif
    }

    private void OnPermissionGranted(string permission)
    {
        Debug.Log("–азрешение на доступ к комнате получено!");
        EnablePlaneDetection();
    }

    private void OnPermissionDenied(string permission)
    {
        Debug.LogWarning("Ќет разрешени€ на доступ к данным комнаты.");
    }

    private void EnablePlaneDetection()
    {
        if (planeManager != null)
        {
            planeManager.enabled = true;
            Debug.Log("ќбнаружение поверхностей включено!");
        }
        else
        {
            Debug.LogError("AR Plane Manager не назначен!");
        }
    }
}
