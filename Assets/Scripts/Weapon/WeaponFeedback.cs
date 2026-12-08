using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

public class WeaponFeedback : MonoBehaviour
{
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

        audioSource.PlayOneShot(
            weapon.attackSound,
            volumeMultiplier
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