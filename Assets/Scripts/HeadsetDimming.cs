using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent, RequireComponent(typeof(Camera))]
public sealed class HeadsetDimming : MonoBehaviour
{
    [SerializeField] Material dimmingMaterial;
    [SerializeField] Mesh quad;
    GameObject overlay;

    void OnEnable()
    {
        if (!dimmingMaterial || !quad) return;
        if (!overlay)
        {
            overlay = new GameObject("Neutral dimming");
            overlay.transform.SetParent(transform, false);
            overlay.transform.localPosition = Vector3.forward * (GetComponent<Camera>().nearClipPlane + .3f);
            overlay.AddComponent<MeshFilter>().sharedMesh = quad;
            var surface = overlay.AddComponent<MeshRenderer>();
            surface.sharedMaterial = dimmingMaterial;
            surface.shadowCastingMode = ShadowCastingMode.Off;
            surface.receiveShadows = false;
            surface.lightProbeUsage = LightProbeUsage.Off;
            surface.reflectionProbeUsage = ReflectionProbeUsage.Off;
            surface.allowOcclusionWhenDynamic = false;
            surface.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            surface.sortingOrder = 32767;
        }
        overlay.SetActive(true);
        SetDimming(GameSettingsPanel.Dimming);
    }

    MaterialPropertyBlock properties;

    public void SetDimming(int percent)
    {
        if (!overlay) return;
        properties ??= new MaterialPropertyBlock();
        properties.SetFloat("_Dimming", Mathf.Clamp(percent, 0, 20) / 100f);
        overlay.GetComponent<MeshRenderer>().SetPropertyBlock(properties);
    }

    void OnDisable()
    {
        if (overlay) overlay.SetActive(false);
    }

    void OnDestroy()
    {
        if (overlay) Destroy(overlay);
    }
}

