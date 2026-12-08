using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public enum SurfaceType
{
    Floor,
    Ceiling,
    Wall
}

public class SurfaceManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ARPlaneManager planeManager;

    [Header("Detected Surfaces")]
    [SerializeField] private List<ARPlane> floors = new();
    [SerializeField] private List<ARPlane> ceilings = new();
    [SerializeField] private List<ARPlane> walls = new();

    [Header("Debug")]
    [SerializeField] private int floorCount;
    [SerializeField] private int ceilingCount;
    [SerializeField] private int wallCount;

    public bool IsReady =>
        floors.Count > 0 &&
        ceilings.Count > 0 &&
        walls.Count > 0;

    private void Update()
    {
        RefreshSurfaces();
    }

    private void RefreshSurfaces()
    {
        floors.Clear();
        ceilings.Clear();
        walls.Clear();

        if (planeManager == null)
            return;

        foreach (ARPlane plane in planeManager.trackables)
        {
            PlaneClassifications classification =
                plane.classifications;

            if ((classification & PlaneClassifications.Floor) != 0)
            {
                floors.Add(plane);
            }
            else if ((classification & PlaneClassifications.Ceiling) != 0)
            {
                ceilings.Add(plane);
            }
            else if ((classification & PlaneClassifications.WallFace) != 0)
            {
                walls.Add(plane);
            }
        }

        floorCount = floors.Count;
        ceilingCount = ceilings.Count;
        wallCount = walls.Count;
    }

    public IReadOnlyList<ARPlane> GetSurfaces(SurfaceType type)
    {
        switch (type)
        {
            case SurfaceType.Floor:
                return floors;

            case SurfaceType.Ceiling:
                return ceilings;

            case SurfaceType.Wall:
                return walls;

            default:
                return System.Array.Empty<ARPlane>();
        }
    }

    public ARPlane GetRandomSurface(SurfaceType type)
    {
        IReadOnlyList<ARPlane> surfaces = GetSurfaces(type);

        if (surfaces.Count == 0)
            return null;

        return surfaces[Random.Range(0, surfaces.Count)];
    }
}