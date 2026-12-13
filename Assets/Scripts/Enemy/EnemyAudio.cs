using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(EnemyHealth),typeof(EnemyController),typeof(EnemyAttack))]
public sealed class EnemyAudio : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] AudioClip movement;
    [SerializeField, Range(0,1)] float movementVolume = .3f;
    [Header("Attack")]
    [SerializeField] AudioClip attack;
    [SerializeField, Range(0,1)] float attackVolume = .55f;
    [Header("Death")]
    [SerializeField] AudioClip death;
    [SerializeField, Range(0,1)] float deathVolume = .6f;

    EnemyHealth health;
    EnemyController controller;
    EnemyAttack combat;
    CreatureMotion creature;
    DemonAnimation demon;
    PlayerHealth player;
    AudioSource motion, voice;
    int hits, beat;
    bool moving;
    float variation;

    void Awake()
    {
        health=GetComponent<EnemyHealth>();
        controller=GetComponent<EnemyController>();
        combat=GetComponent<EnemyAttack>();
        creature=GetComponentInChildren<CreatureMotion>();
        demon=GetComponent<DemonAnimation>();
        voice=Source("Enemy voice",55);
        motion=Source("Enemy movement",160);
        variation=GetInstanceID()*.017f;
    }

    AudioSource Source(string label,int priority)
    {
        var node=new GameObject(label);
        node.transform.SetParent(transform,false);
        var bounds=GetComponent<BoxCollider>();
        if(bounds) node.transform.localPosition=bounds.center;
        var source=node.AddComponent<AudioSource>();
        source.playOnAwake=false;
        source.spatialBlend=1;
        source.dopplerLevel=0;
        source.rolloffMode=AudioRolloffMode.Logarithmic;
        source.minDistance=1;
        source.maxDistance=12;
        source.priority=priority;
        return source;
    }

    void OnEnable()
    {
        hits=combat.CompletedHits;
        health.OnEnemyDied+=Die;
    }
    void Start() => player=FindFirstObjectByType<PlayerHealth>();
    void OnDisable()
    {
        health.OnEnemyDied-=Die;
        if(motion) motion.Stop();
        if(voice) voice.Stop();
        moving=false;
    }

    void LateUpdate()
    {
        if(health.IsDead) return;
        if(hits!=combat.CompletedHits)
        {
            hits=combat.CompletedHits;
            if(attack)
            {
                voice.pitch=1+.045f*Mathf.Sin(variation+hits*4);
                voice.PlayOneShot(attack,attackVolume);
            }
        }
        bool chase=controller.enabled && controller.CurrentState==EnemyState.Chasing;
        if(!movement || !chase || Time.timeScale==0 || (player && player.IsDead))
        {
            if(moving) motion.Stop();
            moving=false;
            return;
        }
        // Use the animation's actual phase so spawn delays and stride changes stay in sync.
        bool flying=creature && creature.bat;
        float phase=demon ? demon.MovementPhase : creature ? creature.MovementPhase : 0;
        int now=Mathf.FloorToInt((phase+Mathf.PI*.5f)/(flying?2*Mathf.PI:Mathf.PI));
        if(!moving || beat!=now)
        {
            motion.loop=!creature && !demon;
            motion.clip=movement;
            motion.volume=movementVolume;
            motion.pitch=1+.075f*Mathf.Sin(variation+now*2.4f);
            motion.Play();
            moving=true;
            beat=now;
        }
    }

    void Die(EnemyHealth victim)
    {
        motion.Stop();
        voice.Stop();
        if(!death)return;
        // The root is removed after 0.3 s. Let the final sound finish in place.
        var tail=voice;
        voice=null;
        tail.transform.SetParent(null,true);
        tail.clip=death;
        tail.pitch=1;
        tail.volume=deathVolume;
        tail.Play();
        Destroy(tail.gameObject,death.length+.08f);
    }
}
