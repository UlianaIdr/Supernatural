
using UnityEngine;
using UnityEngine.Android;

public class ScenePermissionManager : MonoBehaviour
{
    private const string ScenePermission =
        "com.oculus.permission.USE_SCENE";

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (Permission.HasUserAuthorizedPermission(ScenePermission))
        {
            Debug.Log("–азрешение на доступ к данным комнаты уже получено!");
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
    }

    private void OnPermissionDenied(string permission)
    {
        Debug.LogWarning("ѕользователь отказал в доступе к данным комнаты.");
    }
}
