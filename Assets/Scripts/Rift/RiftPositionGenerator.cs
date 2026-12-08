using UnityEngine;
using UnityEngine.XR.ARFoundation;
using Unity.Collections;

public class RiftPositionGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SurfaceManager surfaceManager;
    [SerializeField] private Transform playerCamera;

    [Header("Generation Settings")]
    [SerializeField] private float edgePadding = 0.1f;
    [SerializeField] private float surfaceOffset = 0.02f;
    [SerializeField] private float minPlayerDistance = 1f;
    [SerializeField] private int maxAttempts = 100;

    public bool TryGeneratePosition(
        SurfaceType surfaceType,
        Vector2 riftSize,
        out Vector3 position,
        out Quaternion rotation)
    {
        position = Vector3.zero;
        rotation = Quaternion.identity;

        if (surfaceManager == null)
            return false;

        for (int i = 0; i < maxAttempts; i++)
        {
            ARPlane plane =
                surfaceManager.GetRandomSurface(surfaceType);

            if (plane == null)
                return false;

            float halfWidth = riftSize.x / 2f + edgePadding;
            float halfHeight = riftSize.y / 2f + edgePadding;

            float availableX = plane.size.x / 2f - halfWidth;
            float availableY = plane.size.y / 2f - halfHeight;

            if (availableX <= 0 || availableY <= 0)
                continue;

            Vector3 localCenter =
    plane.transform.InverseTransformPoint(plane.center);

            Vector2 point = new Vector2(
                localCenter.x,
                localCenter.z
            ) + new Vector2(
                Random.Range(-availableX, availableX),
                Random.Range(-availableY, availableY)
            );

            if (!FitsInsideBoundary(
                plane, point, halfWidth, halfHeight))
                continue;

            Vector3 worldPosition =
                plane.transform.TransformPoint(
                    new Vector3(point.x, 0f, point.y)
                );

            if (playerCamera != null &&
                Vector3.Distance(
                    worldPosition,
                    playerCamera.position
                ) < minPlayerDistance)
            {
                continue;
            }

            position = worldPosition +
                plane.normal * surfaceOffset;

            rotation = plane.transform.rotation;

            return true;
        }

        return false;
    }

    private bool FitsInsideBoundary(
        ARPlane plane,
        Vector2 center,
        float halfWidth,
        float halfHeight)
    {
        NativeArray<Vector2> boundary = plane.boundary;

        if (!boundary.IsCreated || boundary.Length < 3)
            return false;

        Vector2[] corners =
        {
            center + new Vector2(-halfWidth, -halfHeight),
            center + new Vector2(-halfWidth, halfHeight),
            center + new Vector2(halfWidth, -halfHeight),
            center + new Vector2(halfWidth, halfHeight)
        };

        foreach (Vector2 corner in corners)
        {
            if (!IsInsidePolygon(corner, boundary))
                return false;
        }

        return true;
    }

    private bool IsInsidePolygon(
        Vector2 point,
        NativeArray<Vector2> polygon)
    {
        bool inside = false;

        for (int i = 0, j = polygon.Length - 1;
             i < polygon.Length;
             j = i++)
        {
            Vector2 a = polygon[i];
            Vector2 b = polygon[j];

            if ((a.y > point.y) != (b.y > point.y) &&
                point.x < (b.x - a.x) *
                (point.y - a.y) / (b.y - a.y) + a.x)
            {
                inside = !inside;
            }
        }

        return inside;
    }
}