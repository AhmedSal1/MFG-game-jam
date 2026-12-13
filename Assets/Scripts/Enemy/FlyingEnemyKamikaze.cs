using UnityEngine;

public class FlyingEnemyKamikaze : Enemy
{
    [Header("Flying Settings")]
    [Tooltip("Height above the player while approaching.")]
    [SerializeField] private float hoverHeight = 3f;
    [Tooltip("Height above the player's pivot targeted during the dive.")]
    [SerializeField] private float attackHeight = 1f;
    [Tooltip("Horizontal distance at which the enemy starts diving.")]
    [SerializeField] private float diveDistance = 6f;
    [SerializeField] private float acceleration = 12f;

    [Header("Explosion")]
    [Tooltip("Distance from the player at which the enemy stops and starts charging.")]
    [SerializeField] private float triggerDistance = 2f;
    [Tooltip("Seconds the player has to escape.")]
    [SerializeField] private float chargeTime = 2f;
    [Tooltip("Must be larger than Trigger Distance.")]
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float explosionDamage = 15f;
    [SerializeField] private ParticleSystem explosionEffect;
    [SerializeField] private AudioClip sfx_Explosion;
    [SerializeField] private AudioClip sfx_ExplosionStart;

    [Header("Visuals")]
    [Tooltip("Child model of this object. The root is never touched.")]
    [SerializeField] private Transform visualModel;
    [SerializeField] private float maxTiltAngle = 20f;
    [SerializeField] private float tiltSmoothing = 6f;
    [SerializeField] private float bobAmplitude = 0.25f;
    [SerializeField] private float bobFrequency = 2f;

    [Header("Charge Warning")]
    [SerializeField] private float maxScaleMultiplier = 1.4f;
    [SerializeField] private float shakeAmount = 0.1f;

    private float baseExplosionDamage;
    private Vector3 smoothedVelocity;
    private Vector3 visualStartLocalPosition;
    private Quaternion visualStartLocalRotation;
    private Vector3 visualStartLocalScale;
    private float bobPhase;

    private bool isCharging;
    private float chargeTimer;

    protected override bool UseGravity => false;

    protected override void Awake()
    {
        base.Awake();

        baseExplosionDamage = explosionDamage;

        agent.enabled = false;
        bobPhase = Random.value * Mathf.PI * 2f;

        if (visualModel != null && (visualModel == transform || !visualModel.IsChildOf(transform)))
        {
            Debug.LogWarning($"{name}: Visual Model must be a child of this object.", this);
            visualModel = null;
        }

        if (visualModel != null)
        {
            visualStartLocalPosition = visualModel.localPosition;
            visualStartLocalRotation = visualModel.localRotation;
            visualStartLocalScale = visualModel.localScale;
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        currentHealth = maxHealth;
        smoothedVelocity = Vector3.zero;
        isCharging = false;
        chargeTimer = 0f;

        if (visualModel != null)
        {
            visualModel.localPosition = visualStartLocalPosition;
            visualModel.localRotation = visualStartLocalRotation;
            visualModel.localScale = visualStartLocalScale;
        }
    }

    protected override void ResetStats()
    {
        base.ResetStats();
        explosionDamage = baseExplosionDamage;
    }

    public override void ApplyDifficulty(float difficulty, float multiplier)
    {
        base.ApplyDifficulty(difficulty, multiplier);
        explosionDamage = baseExplosionDamage * multiplier;
    }

    protected override void Move()
    {
        if (isCharging)
        {
            Charge();
            return;
        }

        Vector3 playerCenter = player.position + Vector3.up * attackHeight;

        if (Vector3.Distance(transform.position, playerCenter) <= triggerDistance && !isCharging)
        {
            SoundFXManger.Instance.PlaySoundFXClip(sfx_ExplosionStart,transform.position,1,true);
            isCharging = true;
            smoothedVelocity = Vector3.zero;
            return;
        }

        Vector3 flat = player.position - transform.position;
        flat.y = 0f;

        float height = flat.magnitude > diveDistance ? hoverHeight : attackHeight;
        Vector3 target = player.position + Vector3.up * height;
        Vector3 desiredVelocity = (target - transform.position).normalized * moveSpeed;

        smoothedVelocity = Vector3.MoveTowards(smoothedVelocity, desiredVelocity, acceleration * Time.deltaTime);

        MoveController(smoothedVelocity);
        UpdateVisuals();
    }

    private void Charge()
    {
        MoveController(Vector3.zero);

        chargeTimer += Time.deltaTime;
        float progress = Mathf.Clamp01(chargeTimer / Mathf.Max(chargeTime, 0.01f));

        if (visualModel != null)
        {
            visualModel.localScale = visualStartLocalScale * Mathf.Lerp(1f, maxScaleMultiplier, progress);
            visualModel.localPosition = visualStartLocalPosition + Random.insideUnitSphere * (shakeAmount * progress);
            visualModel.localRotation = Quaternion.Slerp(visualModel.localRotation, visualStartLocalRotation, tiltSmoothing * Time.deltaTime);
        }

        if (chargeTimer >= chargeTime)
            Explode();
    }

    private void Explode()
    {
        if (explosionEffect != null)
            ParticalManger.instance.PlayPartical(explosionEffect,transform.position);

        Vector3 playerCenter = player.position + Vector3.up * attackHeight;
        SoundFXManger.Instance.PlaySoundFXClip(sfx_Explosion,transform.position,1,true);

        RaycastHit[] hits = Physics.SphereCastAll(transform.position,explosionRadius,transform.forward,0);
        foreach (var hit in hits)
        {
            if(hit.collider.TryGetComponent<PlayerHealth>(out PlayerHealth health))
            {
                Debug.Log(hit.collider);
                health.takeDamage(explosionDamage);
            }
        }
        Die(false);
    }

    private void UpdateVisuals()
    {
        if (visualModel == null) return;

        Vector3 localVelocity = transform.InverseTransformDirection(smoothedVelocity);
        float speed = Mathf.Max(moveSpeed, 0.01f);
        float pitch = Mathf.Clamp(localVelocity.z / speed, -1f, 1f) * maxTiltAngle;
        float roll = -Mathf.Clamp(localVelocity.x / speed, -1f, 1f) * maxTiltAngle;

        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, roll) * visualStartLocalRotation;
        visualModel.localRotation = Quaternion.Slerp(visualModel.localRotation, targetRotation, tiltSmoothing * Time.deltaTime);

        float bob = Mathf.Sin(Time.time * bobFrequency + bobPhase) * bobAmplitude;
        visualModel.localPosition = visualStartLocalPosition + Vector3.up * bob;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerDistance);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
