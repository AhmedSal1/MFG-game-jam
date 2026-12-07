using UnityEngine;

public class FlyingEnemy : Enemy
{
    [Header("Flying Settings")]
    [Tooltip("Height at which the enemy flies relative to the player's position.")]
    [SerializeField] private float hoverHeight = 3f;
    [Tooltip("How quickly the enemy corrects its height.")]
    [SerializeField] private float verticalSpeed = 2f;
    [Tooltip("How fast the enemy accelerates and brakes (higher = more responsive).")]
    [SerializeField] private float acceleration = 8f;
    [Tooltip("Distance beyond the stopping distance at which the enemy starts slowing down.")]
    [SerializeField] private float slowDownDistance = 2f;

    [Header("Visuals")]
    [Tooltip("Child model of this object: it gets tilted and bobbed. The root is never touched.")]
    [SerializeField] private Transform visualModel;
    [Tooltip("Maximum tilt angle (in degrees) forward and sideways.")]
    [SerializeField] private float maxTiltAngle = 20f;
    [SerializeField] private float tiltSmoothing = 6f;
    [SerializeField] private float bobAmplitude = 0.25f;
    [SerializeField] private float bobFrequency = 2f;

    private Vector3 smoothedVelocity;
    private Vector3 visualStartLocalPosition;
    private Quaternion visualStartLocalRotation;
    private float bobPhase;

    protected override bool UseGravity => false;

    protected override void Awake()
    {
        base.Awake();

        agent.enabled = false;

        bobPhase = Random.value * Mathf.PI * 2f;

        if (visualModel != null)
        {
            if (!visualModel.IsChildOf(transform) || visualModel == transform)
            {
                Debug.LogWarning($"{name}: Visual Model must be a child of this object, not the root or an unrelated object.", this);
                visualModel = null;
            }
            else
            {
                visualStartLocalPosition = visualModel.localPosition;
                visualStartLocalRotation = visualModel.localRotation;
            }
        }
    }

    protected override void Move()
    {
        Vector3 target = player.position + Vector3.up * hoverHeight;
        Vector3 toTarget = target - transform.position;

        Vector3 flat = new Vector3(toTarget.x, 0f, toTarget.z);
        float distanceBeyondStop = flat.magnitude - stoppingDistance;
        float speedFactor = slowDownDistance > 0f ? Mathf.Clamp01(distanceBeyondStop / slowDownDistance) : (distanceBeyondStop > 0f ? 1f : 0f);
        Vector3 desiredHorizontal = flat.normalized * (moveSpeed * speedFactor);

        float desiredVertical = Mathf.Clamp(toTarget.y * verticalSpeed, -moveSpeed, moveSpeed);

        Vector3 desiredVelocity = desiredHorizontal + Vector3.up * desiredVertical;

        smoothedVelocity = Vector3.MoveTowards(smoothedVelocity, desiredVelocity, acceleration * Time.deltaTime);

        MoveController(smoothedVelocity);
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (visualModel == null) return;

        Vector3 localVelocity = transform.InverseTransformDirection(smoothedVelocity);
        float pitch = Mathf.Clamp(localVelocity.z / moveSpeed, -1f, 1f) * maxTiltAngle;
        float roll = -Mathf.Clamp(localVelocity.x / moveSpeed, -1f, 1f) * maxTiltAngle;

        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, roll) * visualStartLocalRotation;
        visualModel.localRotation = Quaternion.Slerp(visualModel.localRotation, targetRotation, tiltSmoothing * Time.deltaTime);

        float bob = Mathf.Sin(Time.time * bobFrequency + bobPhase) * bobAmplitude;
        visualModel.localPosition = visualStartLocalPosition + Vector3.up * bob;
    }
}