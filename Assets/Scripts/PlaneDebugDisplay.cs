
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

public class PlaneDebugDisplay : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private TMP_Text debugText;

    private void Update()
    {
        if (planeManager == null || debugText == null)
            return;

        int walls = 0;
        int floors = 0;
        int ceilings = 0;
        int other = 0;

        foreach (ARPlane plane in planeManager.trackables)
        {
            string type = plane.classifications.ToString();

            if (type.Contains("WallFace"))
                walls++;
            else if (type.Contains("Floor"))
                floors++;
            else if (type.Contains("Ceiling"))
                ceilings++;
            else
                other++;
        }

        debugText.text =
            "ROOM SURFACE SCAN\n\n" +
            "Walls: " + walls + "\n" +
            "Floors: " + floors + "\n" +
            "Ceilings: " + ceilings + "\n" +
            "Other: " + other + "\n\n" +
            "Total: " + planeManager.trackables.count;
    }
}
