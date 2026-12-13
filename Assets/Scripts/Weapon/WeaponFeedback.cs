using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class WeaponFeedback : MonoBehaviour
{
    public event System.Action<WeaponDefinition> Used;
    private WeaponController controller;
    private WeaponDefinition looping;
    private AudioSource sustained;

    private void Awake()
    {
        controller = GetComponent<WeaponController>();
        if (!audioSource) audioSource = GetComponent<AudioSource>();
        if (!audioSource) audioSource = gameObject.AddComponent<AudioSource>();
    }

    private void LateUpdate()
    {
        if (looping && (!controller || !controller.GameplayEnabled ||
            controller.CurrentWeapon != looping || !controller.IsTriggerPressed ||
            !enableSound || Time.timeScale == 0 || (health && health.IsDead)))
            StopLoop();
    }

    private PlayerHealth health;
    private void Start() => health = FindFirstObjectByType<PlayerHealth>();
    private void OnDisable() => StopLoop();
    private void StopLoop()
    {
        if (sustained) sustained.Stop();
        looping = null;
    }

    [Header("References")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private HapticImpulsePlayer hapticPlayer;

    [Header("Feedback Settings")]
    [SerializeField] private bool enableSound = true;
    [SerializeField] private bool enableVibration = true;

    [SerializeField, Range(0f, 1f)]
    private float volumeMultiplier = 1f;

    [SerializeField, Range(0f, 1f)]
    private float vibrationMultiplier = 1f;

    public void PlayAttackFeedback(
        WeaponDefinition weapon)
    {
        if (weapon == null)
            return;

        Used?.Invoke(weapon);
        PlaySound(weapon);
        PlayVibration(weapon);
    }

    private void PlaySound(WeaponDefinition weapon)
    {
        if (!enableSound ||
            audioSource == null ||
            weapon.attackSound == null)
        {
            return;
        }

        if (weapon.attackMode == WeaponAttackMode.Continuous)
        {
            if (looping == weapon && sustained && sustained.isPlaying) return;
            if (!sustained)
            {
                sustained = gameObject.AddComponent<AudioSource>();
                sustained.playOnAwake = false;
                sustained.loop = true;
                sustained.outputAudioMixerGroup = audioSource.outputAudioMixerGroup;
                sustained.spatialBlend = audioSource.spatialBlend;
            }
            sustained.volume = audioSource.volume * volumeMultiplier * weapon.soundVolume;
            sustained.clip = weapon.attackSound;
            sustained.Play();
            looping = weapon;
            return;
        }
        StopLoop();
        audioSource.PlayOneShot(
            weapon.attackSound,
            volumeMultiplier * weapon.soundVolume
        );
    }

    private void PlayVibration(WeaponDefinition weapon)
    {
        if (!enableVibration ||
            hapticPlayer == null)
        {
            return;
        }

        float intensity = Mathf.Clamp01(
            weapon.vibrationIntensity *
            vibrationMultiplier
        );

        float duration = Mathf.Max(
            0f,
            weapon.vibrationDuration
        );

        if (intensity <= 0f || duration <= 0f)
            return;

        hapticPlayer.SendHapticImpulse(
            intensity,
            duration
        );
    }
}