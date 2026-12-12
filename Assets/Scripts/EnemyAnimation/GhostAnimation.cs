using UnityEngine;

[RequireComponent(typeof(EnemyAttack))]
public class GhostAnimation : MonoBehaviour
{
    [SerializeField] EnemyHealth enemyHealth;
    [SerializeField] EnemyController enemyController;
    [SerializeField] Transform visual;
    [SerializeField] MeshRenderer cloth;
    [SerializeField] Material mist;
    [SerializeField] Mesh quad;

    EnemyAttack attack;
    MaterialPropertyBlock block;
    Vector3 origin;
    float phase, glide, recovery, windup;
    int hits;
    static readonly int Pose = Shader.PropertyToID("_Pose");

    void Awake()
    {
        attack = GetComponent<EnemyAttack>();
        origin = visual.localPosition;
        phase = (GetInstanceID() & 255) * .02454f;
        block = new MaterialPropertyBlock();
        // Include the full sleeve reach and trailing hem in frustum culling.
        Bounds bounds = cloth.localBounds;
        bounds.Expand(.03f);
        cloth.localBounds = bounds;
    }

    void OnEnable() => enemyHealth.OnEnemyDied += Die;
    void OnDisable() => enemyHealth.OnEnemyDied -= Die;

    void LateUpdate()
    {
        if (enemyHealth.IsDead || !visual) return;
        float dt = Time.deltaTime;
        phase = Mathf.Repeat(phase + dt, 1000f);
        bool chasing = enemyController.CurrentState == EnemyState.Chasing;
        glide = Mathf.MoveTowards(glide, chasing ? 1f : 0f, dt * 5f);
        float remaining = enemyHealth.Definition.attackInterval - attack.AttackElapsed;
        float aim = 0f;
        if (enemyController.CurrentState == EnemyState.Attacking && attack.enabled)
        {
            float pull = Mathf.SmoothStep(0, 1, (.46f - remaining) / .29f);
            aim = -.38f * pull + 1.38f * Mathf.SmoothStep(0, 1, (.17f - remaining) / .17f);
        }
        windup = Mathf.MoveTowards(windup, aim, dt * 16f);
        recovery = Mathf.Max(0, recovery - dt / .3f);
        if (hits != attack.CompletedHits)
        {
            hits = attack.CompletedHits;
            recovery = 1;
            windup = 0;
        }
        float strike = recovery > 0 ? Mathf.SmoothStep(0, 1, recovery) : windup;
        float sway = Mathf.Sin(phase * 2.5f);
        visual.localPosition = origin + new Vector3(.018f * sway,
            .036f * Mathf.Sin(phase * 3.8f), .125f * strike);
        visual.localRotation = Quaternion.Euler(7 * glide + 13 * strike, 3 * sway, 4 * sway);
        block.SetVector(Pose, new Vector4(phase, glide, strike, 0));
        cloth.SetPropertyBlock(block);
    }

    void Die(EnemyHealth victim)
    {
        // Only the visual survives the gameplay object's destruction.
        visual.SetParent(null, true);
        visual.gameObject.AddComponent<GhostDissolve>().Begin(cloth, block, mist, quad);
        enabled = false;
    }
}
