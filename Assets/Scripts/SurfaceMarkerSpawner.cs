using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Collections.Generic;

public class SurfaceMarkerSpawner : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private GameObject markerPrefab;

    private Dictionary<ARPlane, GameObject> markers = new();

    private void Update()
    {
        if (planeManager == null || markerPrefab == null)
            return;

        foreach (ARPlane plane in planeManager.trackables)
        {
            if (!markers.ContainsKey(plane))
            {
                GameObject marker = Instantiate(markerPrefab);
                markers.Add(plane, marker);
            }

            GameObject currentMarker = markers[plane];

            currentMarker.transform.position =
                plane.center + plane.normal * 0.06f;

            currentMarker.transform.rotation =
                plane.transform.rotation;
        }

        List<ARPlane> removedPlanes = new();

        foreach (var pair in markers)
        {
            if (pair.Key == null)
            {
                Destroy(pair.Value);
                removedPlanes.Add(pair.Key);
            }
        }

        foreach (ARPlane plane in removedPlanes)
        {
            markers.Remove(plane);
        }
    }
}