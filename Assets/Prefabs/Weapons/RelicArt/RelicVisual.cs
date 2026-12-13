using UnityEngine;

// Visuals only. The gameplay controller owns timing and hit tests.
public sealed class RelicVisual : MonoBehaviour
{
    public WeaponType kind;
    public Material effect, waterSheet;
    public Transform art;
    public GameObject stopper;
    public bool waterDrop;
    ParticleSystem particles;
    LineRenderer beam, stream;
    WeaponFeedback feedback;
    float strength, pour, clock, length;
    bool held;
    readonly ParticleSystem.Particle[] points = new ParticleSystem.Particle[96];

    void Awake()
    {
        if (kind==WeaponType.Cross)
        {
            beam=new GameObject("Radiance").AddComponent<LineRenderer>();
            beam.transform.SetParent(transform,false);
            beam.sharedMaterial=effect;
            beam.useWorldSpace=true;
            beam.positionCount=2;
            beam.textureMode=LineTextureMode.Stretch;
            beam.startWidth=.115f;
            beam.endWidth=.115f;
            beam.enabled=false;
            return;
        }
        particles=new GameObject("Wisps").AddComponent<ParticleSystem>();
        particles.transform.SetParent(transform,false);
        particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        var main=particles.main;
        main.playOnAwake=false;
        main.simulationSpace=kind==WeaponType.HolyFire?ParticleSystemSimulationSpace.Local:ParticleSystemSimulationSpace.World;
        main.maxParticles=128;
        main.gravityModifier=waterDrop?.36f:.64f;
        main.startSpeed=0;
        var emission=particles.emission;emission.enabled=false;
        var shape=particles.shape;shape.enabled=false;
        var renderer=particles.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial=effect;
        renderer.renderMode=ParticleSystemRenderMode.Billboard;
        renderer.maxParticleSize=.7f;
        if(kind==WeaponType.HolyWater)
        {
            var size=particles.sizeOverLifetime;size.enabled=true;
            size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.EaseInOut(0,1,1,0));
            particles.Play();
            if(!waterDrop)
            {
                stream=new GameObject("Pour").AddComponent<LineRenderer>();
                stream.transform.SetParent(transform,false);
                stream.sharedMaterial=waterSheet;
                stream.useWorldSpace=true;
                stream.positionCount=32;
                stream.widthCurve=new AnimationCurve(new Keyframe(0,.026f),new Keyframe(.24f,.031f),
                    new Keyframe(.6f,.017f),new Keyframe(1,0));
                stream.enabled=false;
            }
        }
    }

    void OnEnable()
    {
        if (stopper)
        {
            feedback=GetComponentInParent<WeaponFeedback>();
            if(feedback)feedback.Used+=Splash;
        }
    }
    void OnDisable()
    {
        if(feedback)feedback.Used-=Splash;
        if(beam)beam.enabled=false;
        if(stream)stream.enabled=false;
        if(stopper)stopper.SetActive(true);
        held=false;pour=strength=0;
    }
    void Splash(WeaponDefinition item)
    {
        if(item.weaponType!=WeaponType.HolyWater)return;
        pour=.52f;
        stopper.SetActive(false);
    }
    public void Show(bool active,Vector3 target,float range)
    {
        held=active;length=range;
        if(!beam)return;
        beam.enabled=active;
        if(!active)return;
        beam.SetPosition(0,transform.TransformPoint(0,.105f,.008f));
        beam.SetPosition(1,target);
    }
    void LateUpdate()
    {
        clock+=Time.deltaTime;
        if(kind==WeaponType.HolyFire)
        {
            strength=Mathf.MoveTowards(strength,held?1:0,Time.deltaTime*(held?5:8));
            Burn();
        }
        else if(kind==WeaponType.HolyWater) Water();
    }

    void Burn()
    {
        int count=0;
        // Layer animated flame lobes, with smaller, faster sparks at the perimeter.
        for(int i=0;i<94;i++)
        {
            bool idle=i<13, spark=i>=72;
            if(!idle && strength<=0) break;
            float seed=i*2.399963f;
            float t=Mathf.Repeat(i*.618034f+clock*(idle?2.45f:1.75f+.28f*Mathf.Sin(seed)),1);
            float a=seed+clock*3+4*t;
            float radius=idle?.018f*t:strength*(.012f+.132f*t)*(spark?1.9f:1);
            Vector3 p=new Vector3(radius*Mathf.Cos(a),.218f,0);
            if(idle)p.y+=t*(.118f-.042f*strength);
            else {p.z=length*strength*t;p.y+=radius*Mathf.Sin(a);}
            float size=idle?.084f*(1+.72f*strength):strength*(.105f+.25f*t);
            if(spark)size=.004f+.009f*Mathf.Repeat(seed,1);
            points[count++]=new ParticleSystem.Particle {
                position=p, startSize=size*(1-t*t),rotation=seed*58+clock*68,
                startColor=new Color(1,spark?.67f:Mathf.Lerp(.68f,.03f,t),.012f,spark?.95f:.54f*(1-t*t)),
                remainingLifetime=2,startLifetime=2,randomSeed=(uint)(i+1)
            };
        }
        particles.SetParticles(points,count);
    }

    float drops;
    void Water()
    {
        if(!waterDrop)
        {
            pour=Mathf.Max(0,pour-Time.deltaTime);
            stopper.SetActive(pour<=0);
            float tilt=Mathf.SmoothStep(0,1,Mathf.Min((.52f-pour)/.09f,pour/.19f));
            art.localRotation=Quaternion.Euler(83*tilt,0,0);
            stream.enabled=pour>.115f && pour<.465f;
            if(stream.enabled)
            {
                float front=Mathf.Min(.205f,.465f-pour);
                float tail=Mathf.Max(0,.265f-pour);
                Vector3 lip=art.TransformPoint(0,.098f,0);
                for(int j=0;j<32;j++)
                {
                    float age=Mathf.Lerp(tail,front,j/31f);
                    float wobble=age*.047f*Mathf.Sin(93*(clock-age));
                    stream.SetPosition(j,lip+transform.TransformDirection(new Vector3(wobble,age*.26f+wobble*.46f,age*4.65f))
                        +Vector3.down*(3.14f*age*age));
                }
            }
            if(pour<.19f || pour>.465f)return;
        }
        drops+=Time.deltaTime*(waterDrop?100:255);
        Vector3 mouth=waterDrop?transform.position:art.TransformPoint(0,.098f,0);
        int n=Mathf.Min(28,(int)drops);drops-=Mathf.Floor(drops);
        for(int i=0;i<n;i++)
        {
            float a=(clock*217+i*2.7f)*2.39996f;
            float f=Mathf.Repeat(a*.397f,1);
            Vector3 scatter=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0)*(.09f+.58f*f*f);
            Vector3 v=transform.TransformDirection(scatter+Vector3.up*.21f+Vector3.forward*(waterDrop?1.65f:4.85f-f*.95f));
            particles.Emit(new ParticleSystem.EmitParams {
                position=mouth+v*(Time.deltaTime*i/n),velocity=v,
                startLifetime=waterDrop?.12f:.22f+.16f*f,
                startSize=(waterDrop?.018f:.017f)*(1-.78f*f),
                startColor=Color.white
            },1);
        }
    }
}

