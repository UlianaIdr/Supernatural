using UnityEngine;

public sealed class GhostDissolve : MonoBehaviour
{
    const float DissolveTime = .22f;
    const float MistTime = .42f;
    static readonly int Pose = Shader.PropertyToID("_Pose");
    static readonly int Age = Shader.PropertyToID("_Age");
    MeshRenderer cloth;
    MaterialPropertyBlock block;
    Material mist;
    Mesh quad;
    Vector4 pose;
    float elapsed;
    bool smoking;

    public void Begin(MeshRenderer body, MaterialPropertyBlock properties, Material smoke, Mesh billboard)
    {
        cloth = body;
        block = properties;
        mist = smoke;
        quad = billboard;
        pose = block.GetVector(Pose);
    }

    void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        if (!smoking && elapsed < DissolveTime)
        {
            float t = elapsed / DissolveTime;
            pose.w = t;
            pose.x += Time.unscaledDeltaTime;
            block.SetVector(Pose, pose);
            transform.localScale = Vector3.one * (1 - .66f * t * t);
            transform.Rotate(0, 125 * Time.unscaledDeltaTime, 0);
        }
        else
        {
            if (!smoking)
            {
                smoking = true;
                elapsed = 0;
                transform.localScale = Vector3.one;
                cloth.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                cloth.transform.localScale = Vector3.one;
                cloth.GetComponent<MeshFilter>().sharedMesh = quad;
                cloth.sharedMaterial = mist;
                cloth.localBounds = new Bounds(Vector3.zero, Vector3.one * 1.5f);
                block.Clear();
            }
            block.SetFloat(Age, elapsed / MistTime);
            if (elapsed >= MistTime) Destroy(gameObject);
        }
        cloth.SetPropertyBlock(block);
    }
}
