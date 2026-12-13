using UnityEngine;
using System.Collections.Generic;

public sealed class CreatureMotion : MonoBehaviour
{
    public float MovementPhase => phase;
    public bool bat;
    EnemyHealth hp;
    EnemyAttack attack;
    EnemyController controller;
    float phase, stride, recovery, life, floor, speed;
    int hits;
    bool dead;
    Vector3 start;
    Quaternion initial;
    enum Part { Leg, Knee, Abdomen, Fang, Wing, Fore, Finger, Jaw, Head }
    struct Joint
    {
        public Transform bone;
        public Quaternion rest;
        public Vector3 roll, yaw, pitch;
        public Part part;
        public float side, beat;
        public bool front;
    }
    readonly List<Joint> joints = new();

    void Awake()
    {
        hp = GetComponentInParent<EnemyHealth>();
        attack = hp.GetComponent<EnemyAttack>();
        controller = hp.GetComponent<EnemyController>();
        phase = (GetInstanceID() & 255) * .02454f;
        foreach (var b in GetComponentsInChildren<Transform>(true))
        {
            string n = b.name;
            Part part;
            if (n.Contains("_Coxa")) part=Part.Leg;
            else if (n.Contains("_Tibia")) part=Part.Knee;
            else if (n=="Abdomen") part=Part.Abdomen;
            else if (n.Contains("Fang") || n.Contains("Pedipalp")) part=Part.Fang;
            else if (n.StartsWith("UpperWing")) part=Part.Wing;
            else if (n.StartsWith("ForeWing")) part=Part.Fore;
            else if (n.StartsWith("Digit")) part=Part.Finger;
            else if (n=="Jaw") part=Part.Jaw;
            else if (n=="Head") part=Part.Head;
            else continue;
            var axes=Quaternion.Inverse(b.parent.rotation)*transform.rotation;
            float side=transform.InverseTransformPoint(b.position).x < 0 ? -1 : 1;
            joints.Add(new Joint {bone=b,rest=b.localRotation,part=part,side=side,
                roll=axes*Vector3.forward,yaw=axes*Vector3.up,pitch=axes*Vector3.right,
                beat=side*((n.Contains("_02_")||n.Contains("_04_"))?-1:1),front=n.Contains("_01_")});
        }
    }

    void OnEnable() { if (hp) hp.OnEnemyDied += Die; }
    void OnDisable() { if (hp) hp.OnEnemyDied -= Die; }

    void Die(EnemyHealth victim)
    {
        hp.OnEnemyDied -= Die;
        dead=true;
        floor=hp.transform.position.y;
        if (bat)
        {
            float best=float.PositiveInfinity;
            var surfaces=FindFirstObjectByType<SurfaceManager>();
            if (surfaces)
                foreach (var plane in surfaces.GetSurfaces(SurfaceType.Floor))
                {
                    if (!plane || plane.center.y>transform.position.y) continue;
                    Vector3 delta=plane.center-transform.position;
                    float dist=delta.x*delta.x+delta.z*delta.z;
                    if (dist<best) { best=dist; floor=plane.center.y; }
                }
            if (float.IsPositiveInfinity(best))
                floor=Mathf.Min(0,transform.position.y-.15f);
        }
        transform.SetParent(null,true);
        start=transform.position;
        initial=bat ? transform.rotation : hp.transform.rotation;
    }

    void LateUpdate()
    {
        float dt=Time.deltaTime;
        if (dead)
        {
            life+=dt;
            float fold=Mathf.SmoothStep(0,1,life/.18f);
            Pose(0,fold);
            if (bat)
            {
                speed+=9.81f*dt;
                Vector3 p=transform.position-Vector3.up*(speed*dt);
                transform.rotation=initial*Quaternion.Euler(68*fold,0,26*fold);
                if (p.y<=floor+.075f) { Destroy(gameObject); return; }
                transform.position=p;
            }
            else
            {
                float t=Mathf.SmoothStep(0,1,life/.36f);
                transform.rotation=initial*Quaternion.Euler(0,0,180*t);
                transform.position=Vector3.Lerp(start,new Vector3(start.x,floor+.078f,start.z),t)
                    +Vector3.up*(.125f*Mathf.Sin(t*Mathf.PI));
                if (life>=.64f) Destroy(gameObject);
            }
            return;
        }
        if (!hp.Definition) return;
        stride=Mathf.MoveTowards(stride,controller.CurrentState==EnemyState.Chasing?1:0,dt*7);
        phase+=dt*(bat?22:Mathf.Lerp(5,19,stride));
        recovery=Mathf.Max(0,recovery-dt/.26f);
        if (hits!=attack.CompletedHits) {hits=attack.CompletedHits; recovery=1;}
        float strike=Mathf.SmoothStep(0,1,recovery);
        if (controller.CurrentState==EnemyState.Attacking && attack.enabled && recovery==0)
        {
            float left=hp.Definition.attackInterval-attack.AttackElapsed;
            strike=1.35f*Mathf.SmoothStep(0,1,(.16f-left)/.16f)-.35f*Mathf.SmoothStep(0,1,(.4f-left)/.22f);
        }
        float wave=Mathf.Sin(phase);
        float y=bat?.02f+.027f*Mathf.Sin(phase*.5f)-.009f*wave:.084f+.003f*stride*wave*wave;
        transform.localPosition=new Vector3(0,y+(bat?-.018f:.036f)*strike,(bat?.135f:.09f)*strike);
        transform.localRotation=Quaternion.Euler(bat?9*stride+18*strike:-17*strike,0,(bat?4:1.6f)*Mathf.Sin(phase*.5f));
        Pose(strike,0);
    }

    void Pose(float strike,float fold)
    {
        float wave=Mathf.Sin(phase), sweep=Mathf.Cos(phase);
        foreach (var j in joints)
        {
            float roll=0,yaw=0,pitch=0;
            switch(j.part)
            {
                case Part.Leg:
                    roll=12*stride*Mathf.Max(0,j.beat*wave)+(j.front?24*strike:0)-32*fold;
                    yaw=13*stride*j.beat*sweep-(j.front?16*strike:0); break;
                case Part.Knee: roll=-6*stride*j.beat*wave-41*fold; break;
                case Part.Abdomen: pitch=4*wave+10*strike; break;
                case Part.Fang: pitch=-25*strike; yaw=12*strike; break;
                case Part.Wing: roll=-20+43*wave; yaw=12+9*sweep-28*strike; break;
                case Part.Fore: roll=-9+23*Mathf.Sin(phase-.9f); yaw=15*sweep; break;
                case Part.Finger: roll=10*Mathf.Sin(phase-1.6f); break;
                case Part.Jaw: pitch=5+32*strike; break;
                case Part.Head: pitch=-7*stride-11*strike; break;
            }
            if (bat)
            {
                roll=Mathf.Lerp(roll,j.part==Part.Wing?-62:j.part==Part.Fore?-38:0,fold);
                yaw=Mathf.Lerp(yaw,j.part==Part.Wing?48:0,fold);
            }
            j.bone.localRotation=Quaternion.AngleAxis(j.side*roll,j.roll)*
                Quaternion.AngleAxis(j.side*yaw,j.yaw)*Quaternion.AngleAxis(pitch,j.pitch)*j.rest;
        }
    }
}

