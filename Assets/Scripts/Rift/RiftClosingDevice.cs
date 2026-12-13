using UnityEngine;
using UnityEngine.InputSystem;

public class RiftClosingDevice : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform rayOrigin;
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private InputActionReference triggerAction;

    [Header("Ray Settings")]
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private LayerMask riftLayer;

    [Header("Input Settings")]
    [SerializeField] private float triggerThreshold = 0.5f;

    [Header("Ray Colors")]
    [SerializeField] private Color defaultColor = Color.cyan;
    [SerializeField] private Color targetColor = Color.green;
    [SerializeField] private Color closingColor = new Color(.035f, .67f, 1f);
    [SerializeField] private Vector3 visualOffset = new Vector3(0, .044f, .120f);
    private MaterialPropertyBlock beamProperties;
    private static readonly int Power = Shader.PropertyToID("_Power");

    [Header("Debug")]
    [SerializeField] private RiftController currentTarget;
    [SerializeField] private RiftController closingTarget;
    [SerializeField] private bool triggerPressed;
    [SerializeField] private float closingProgress;

    [Header("Gameplay State")]
    [SerializeField] private bool gameplayEnabled = true;

    public bool GameplayEnabled => gameplayEnabled;

    public float ClosingProgress => closingTarget != null
    ? closingTarget.ClosingProgress
    : 0f;

    public bool IsClosing => closingTarget != null &&
        closingTarget.CurrentState == RiftState.Closing;

    private void Update()
    {
        if (!gameplayEnabled)
            return;

        if (rayOrigin == null || lineRenderer == null)
            return;

        UpdateInput();
        UpdateRay();
        UpdateClosing();
        UpdateRayColor();
    }

    private void UpdateInput()
    {
        triggerPressed =
            triggerAction != null &&
            triggerAction.action != null &&
            triggerAction.action.enabled &&
            triggerAction.action.ReadValue<float>() >= triggerThreshold;
    }

    private void UpdateRay()
    {
        Vector3 start = rayOrigin.position;
        Vector3 direction = rayOrigin.forward;
        Vector3 end = start + direction * maxDistance;

        currentTarget = null;

        if (Physics.Raycast(
            start,
            direction,
            out RaycastHit hit,
            maxDistance,
            riftLayer,
            QueryTriggerInteraction.Collide))
        {
            end = hit.point;

            RiftController rift =
                hit.collider.GetComponentInParent<RiftController>();

            if (rift != null &&
                (rift.CurrentState == RiftState.Active ||
                 rift.CurrentState == RiftState.Closing))
            {
                currentTarget = rift;
            }
        }

        lineRenderer.positionCount = 2;
        // The visible beam starts at the model. Keep portal detection on the original ray.
        lineRenderer.SetPosition(0, rayOrigin.TransformPoint(visualOffset));
        lineRenderer.SetPosition(1, end);
    }

    private void UpdateClosing()
    {
        if (closingTarget != null)
        {
            if (!triggerPressed ||
                currentTarget != closingTarget ||
                closingTarget.CurrentState != RiftState.Closing)
            {
                CancelCurrentClosing();
            }
        }

        if (triggerPressed &&
            currentTarget != null &&
            closingTarget == null &&
            currentTarget.CurrentState == RiftState.Active)
        {
            closingTarget = currentTarget;
            closingTarget.StartClosing();
        }

        closingProgress = closingTarget != null
            ? closingTarget.ClosingProgress
            : 0f;
    }

    private void CancelCurrentClosing()
    {
        if (closingTarget != null)
        {
            closingTarget.CancelClosing();
        }

        closingTarget = null;
        closingProgress = 0f;
    }

    private void UpdateRayColor()
    {
        bool active = triggerPressed || IsClosing;
        Color color = active ? closingColor : currentTarget ? targetColor : defaultColor;
        lineRenderer.widthMultiplier = active ? .095f : .024f;
        lineRenderer.startColor = lineRenderer.endColor = color;
        beamProperties ??= new MaterialPropertyBlock();
        beamProperties.SetFloat(Power, active ? 1f : 0f);
        lineRenderer.SetPropertyBlock(beamProperties);
    }

    private void OnDisable()
    {
        CancelCurrentClosing();

        if (lineRenderer != null)
            lineRenderer.enabled = false;
    }

    private void OnEnable()
    {
        if (lineRenderer != null)
            lineRenderer.enabled = gameplayEnabled;
    }

    public void SetGameplayEnabled(bool value)
    {
        gameplayEnabled = value;

        if (!value)
        {
            if (closingTarget != null &&
                closingTarget.CurrentState == RiftState.Closing)
            {
                closingTarget.CancelClosing();
            }

            closingTarget = null;
        }

        if (lineRenderer != null)
        {
            lineRenderer.enabled = value;
        }
    }
}
