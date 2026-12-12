using UnityEngine;

public class RiftVisualAnimator : MonoBehaviour
{
    [Header("Animated Objects")]
    [SerializeField] private Transform swirl;
    [SerializeField] private Transform tunnel;
    [SerializeField] private Transform embers;

    [Header("Rotation Axis")]
    [SerializeField]
    private Vector3 rotationAxis =
        Vector3.forward;

    [Header("Rotation Speed")]
    [SerializeField] private float swirlSpeed = 36f;
    [SerializeField] private float tunnelSpeed = -8f;
    [SerializeField] private float embersSpeed = 12f;

    [Header("Pulse Settings")]
    [SerializeField] private bool enablePulse = true;

    [SerializeField, Min(0f)]
    private float pulseSpeed = 0.6f;

    [SerializeField, Range(0f, 0.2f)]
    private float pulseAmount = 0.025f;

    private Quaternion swirlStartRotation;
    private Quaternion tunnelStartRotation;
    private Quaternion embersStartRotation;

    private Vector3 swirlStartScale;

    private float elapsedTime;

    private void Awake()
    {
        if (swirl != null)
        {
            swirlStartRotation = swirl.localRotation;
            swirlStartScale = swirl.localScale;
        }

        if (tunnel != null)
        {
            tunnelStartRotation = tunnel.localRotation;
        }

        if (embers != null)
        {
            embersStartRotation = embers.localRotation;
        }
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;

        Vector3 axis = rotationAxis.sqrMagnitude > 0.001f
            ? rotationAxis.normalized
            : Vector3.forward;

        RotateObject(
            swirl,
            swirlStartRotation,
            swirlSpeed,
            axis
        );

        RotateObject(
            tunnel,
            tunnelStartRotation,
            tunnelSpeed,
            axis
        );

        RotateObject(
            embers,
            embersStartRotation,
            embersSpeed,
            axis
        );

        if (swirl != null)
        {
            float pulse = enablePulse
                ? 1f + Mathf.Sin(
                    elapsedTime * pulseSpeed * Mathf.PI * 2f
                ) * pulseAmount
                : 1f;

            swirl.localScale = swirlStartScale * pulse;
        }
    }

    private void RotateObject(
        Transform target,
        Quaternion initialRotation,
        float speed,
        Vector3 axis)
    {
        if (target == null)
            return;

        float angle = Mathf.Repeat(
            elapsedTime * speed,
            360f
        );

        target.localRotation =
            initialRotation *
            Quaternion.AngleAxis(angle, axis);
    }
}