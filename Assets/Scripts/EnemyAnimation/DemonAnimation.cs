using UnityEngine;
using System.Collections.Generic;

public class DemonAnimation : MonoBehaviour
{
    public float MovementPhase => phase;
    [SerializeField] EnemyHealth enemyHealth;
    [SerializeField] EnemyController enemyController;
    [SerializeField] DemonSpawnAnimation spawnAnimation;
    [SerializeField] Transform visual;
    public SkinnedMeshRenderer body;
    public MeshRenderer flare;
    EnemyAttack attack;
    readonly Dictionary<string, Joint> joints = new();
    MaterialPropertyBlock block;
    static readonly int Flash = Shader.PropertyToID("_Flash");
    float phase, stride, clock, recoil, deathTime, side = 1;
    int hits;
    bool dying;

    struct Joint
    {
        public Transform bone;
        public Quaternion rest, basis, upright;
    }

    void Awake()
    {
        block = new MaterialPropertyBlock(); attack = GetComponent<EnemyAttack>();
        foreach (var b in body.bones)
            joints[b.name] = new Joint { bone=b, rest=b.localRotation,
                upright=Quaternion.Inverse(visual.rotation)*b.rotation, basis=Quaternion.Inverse(b.parent.rotation)*visual.rotation };
        flare.enabled=false;
        phase=(GetInstanceID() & 255)*.02454f;
    }

    void OnEnable() => enemyHealth.OnEnemyDied += Die;
    void OnDisable() => enemyHealth.OnEnemyDied -= Die;

    void Die(EnemyHealth victim)
    {
        dying=true;
        flare.enabled=true;
        ApplyFlash(1);
    }

    void ApplyFlash(float amount)
    {
        block.SetFloat(Flash,amount);
        flare.SetPropertyBlock(block);
        body.SetPropertyBlock(block);
    }

    void LateUpdate()
    {
        if (dying)
        {
            deathTime+=Time.deltaTime;
            if(deathTime>=.075f) body.enabled=false;
            ApplyFlash(1-Mathf.SmoothStep(0,1,(deathTime-.04f)/.21f));
            if(deathTime>=.25f) flare.enabled=false;
            return;
        }
        if (spawnAnimation.IsSpawning || !enemyHealth.Definition) return;
        float dt=Time.deltaTime;
        clock+=dt;
        stride=Mathf.MoveTowards(stride,enemyController.enabled &&
            enemyController.CurrentState==EnemyState.Chasing ? 1:0,dt*5);
        phase+=dt*stride*enemyHealth.Definition.moveSpeed*Mathf.PI/.31f;
        recoil=Mathf.Max(0,recoil-dt/.42f);
        if(hits!=attack.CompletedHits)
        {
            hits=attack.CompletedHits;
            recoil=1;
        }
        float left=enemyHealth.Definition.attackInterval-attack.AttackElapsed;
        if(!attack.enabled || enemyController.CurrentState!=EnemyState.Attacking) left=10;
        if(recoil==0) side=(hits%2==0)?1:-1;
        float swing=Mathf.SmoothStep(0,1,(.22f-left)/.22f);
        float wind=Mathf.SmoothStep(0,1,(.68f-left)/.43f)*(1-swing);
        Pose(wind,Mathf.Max(swing,Mathf.SmoothStep(0,1,recoil)));
    }

    // Rotation axes are in the rest frame of the model, independent of FBX bone roll.
    void Turn(string name,float x,float y,float z)
    {
        Joint j=joints[name];
        j.bone.localRotation=j.basis*Quaternion.Euler(x,y,z)*Quaternion.Inverse(j.basis)*j.rest;
    }

    void Pose(float wind,float strike)
    {
        float step=Mathf.Sin(phase)*stride, breath=Mathf.Sin(clock*2.7f);
        visual.localPosition=new Vector3(.018f*step,.016f*stride*Mathf.Abs(Mathf.Cos(phase)),.075f*strike);
        Turn("Hips",0,-5*step,2*step);
        Turn("Spine",4*stride+1.6f*breath-10*wind+17*strike,10*step+side*(29*wind-34*strike),-side*6*strike);
        Turn("Skull",-3*stride-9*strike,-5*step-side*(20*wind-18*strike),0);
        Turn("TailBase",6*breath,16*Mathf.Sin(clock*2.3f)-10*step,0);
        Turn("TailTip",8*Mathf.Sin(clock*3),22*Mathf.Sin(clock*2.3f-.9f),0);
        Limb(1,step,wind,strike);
        Limb(-1,-step,wind,strike);
    }

    void Limb(float s,float step,float wind,float strike)
    {
        bool right=s>0;
        float lift=stride*Mathf.Max(0,s*Mathf.Cos(phase));
        float bend=24*lift;
        Turn(right?"ThighL":"ThighR",-15*step-.58f*bend,0,0);
        Turn(right?"ShinL":"ShinR",bend,0,0);
        Turn(right?"FootL":"FootR",15*step-.42f*bend,0,0);
        bool active=side==s;
        Turn(right?"ArmL":"ArmR",17*step+(active?22*wind-101*strike:-28*wind+12*strike),
            -s*12*strike,s*(5+(active?52*wind+7*strike:15*strike)));
        Turn(right?"ClawL":"ClawR",-10-(active?76*wind:12*wind),-s*19*strike,0);
        var chain=joints[right?"ChainL":"ChainR"];
        float lag=12*step+(active?18*wind-34*strike:0);
        chain.bone.rotation=visual.rotation*Quaternion.Euler(lag,0,s*5)*chain.upright;
        Turn(right?"WingL":"WingR",0,s*(9+8*Mathf.Sin(clock*3)+23*wind-17*strike),s*(3*step+9*wind));
        Turn(right?"MembraneL":"MembraneR",0,s*(10*Mathf.Sin(clock*3-.8f)+14*wind-10*strike),0);
    }
}


