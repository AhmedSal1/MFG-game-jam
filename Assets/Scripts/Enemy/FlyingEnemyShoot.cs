using UnityEngine;

public class FlyingEnemyShoot : Enemy
{
    [Header("Flying Settings")]
    [SerializeField] private float hoverHeight = 3f;
    [SerializeField] private float verticalSpeed = 2f;
    [SerializeField] private float acceleration = 8f;

    [Header("Combat Movement")]
    [SerializeField] private float optimalDistance = 8f;
    [SerializeField] private float distanceTolerance = 0.75f;
    [SerializeField] private float attackRange = 12f;

    [Header("Shooting Settings")]
    [SerializeField] private GameObject projectile;
    [SerializeField] private Transform shootingPoint;
    [SerializeField] private float projectileSpeed = 15f;
    [SerializeField] private float projectileScale = 1f;
    [SerializeField] private float projectileDamage = 10f;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private float aimDelay = 0.3f;

    [Header("Visuals")]
    [SerializeField] private Transform visualModel;
    [SerializeField] private float maxTiltAngle = 20f;
    [SerializeField] private float tiltSmoothing = 6f;
    [SerializeField] private float bobAmplitude = 0.25f;
    [SerializeField] private float bobFrequency = 2f;
    [SerializeField] private AudioClip shootSfx;

    private Vector3 smoothedVelocity;

    private Vector3 visualStartLocalPosition;
    private Quaternion visualStartLocalRotation;

    private float baseProjectileDamage;
    private float bobPhase;
    private float nextShotTime;
    private float aimTimer;

    protected override bool UseGravity => false;

    protected override void Awake()
    {
        base.Awake();

        baseProjectileDamage = projectileDamage;

        agent.enabled = false;

        bobPhase = Random.value * Mathf.PI * 2f;

        if (visualModel != null)
        {
            visualStartLocalPosition = visualModel.localPosition;
            visualStartLocalRotation = visualModel.localRotation;
        }
    }

    protected override void Move()
    {
        Vector3 target = player.position + Vector3.up * hoverHeight;

        Vector3 toTarget = target - transform.position;

        Vector3 flatDirection = new Vector3(toTarget.x, 0f, toTarget.z);

        float distance = flatDirection.magnitude;

        Vector3 desiredHorizontal = Vector3.zero;

        float distanceError = distance - optimalDistance;

        if (Mathf.Abs(distanceError) > distanceTolerance)
        {
            float direction = Mathf.Sign(distanceError);

            float speedFactor = Mathf.Clamp01((Mathf.Abs(distanceError) - distanceTolerance) / Mathf.Max(optimalDistance, 0.01f));

            desiredHorizontal = flatDirection.normalized * direction * moveSpeed * speedFactor;
        }

        float desiredVertical = Mathf.Clamp(toTarget.y * verticalSpeed, -moveSpeed, moveSpeed);

        Vector3 desiredVelocity = desiredHorizontal + Vector3.up * desiredVertical;

        smoothedVelocity = Vector3.MoveTowards(smoothedVelocity, desiredVelocity, acceleration * Time.deltaTime);

        MoveController(smoothedVelocity);

        HandleShooting(distance);

        UpdateVisuals();
    }

    protected override void ResetStats()
    {
        base.ResetStats();
        projectileDamage = baseProjectileDamage;
    }

    public override void ApplyDifficulty(float difficulty, float multiplier)
    {
        base.ApplyDifficulty(difficulty, multiplier);
        projectileDamage = baseProjectileDamage * multiplier;
    }

    private void HandleShooting(float distance)
    {
        if (shootingPoint == null || distance > attackRange)
        {
            aimTimer = 0f;
            return;
        }

        Vector3 aimPosition = player.position + Vector3.up;
        Vector3 direction = (aimPosition - shootingPoint.position).normalized;

        aimTimer += Time.deltaTime;
        if (aimTimer < aimDelay) return;

        if (Time.time >= nextShotTime)
        {
            Shoot(direction);
            nextShotTime = Time.time + 1f / Mathf.Max(fireRate, 0.01f);
        }
    }

    private void Shoot(Vector3 direction)
    {
        if (projectile == null || shootingPoint == null)
            return;

        GameObject bullet = ObjectPoolingManger.SpawnObject(projectile, shootingPoint.position, Quaternion.LookRotation(direction));

        EnemyProjectile projectileComponent = bullet.GetComponent<EnemyProjectile>();
        
        SoundFXManger.Instance.PlaySoundFXClip(shootSfx,transform.position,1,true);

        if (projectileComponent != null)
        {
            projectileComponent.Initialize(projectileSpeed, projectileDamage);
        }
        else
        {
            Debug.LogWarning($"{name}: Projectile has no fireBallProjectile component.");

            Destroy(bullet);
        }
    }

    protected override Vector3 GetLookDirection(Vector3 horizontalVelocity)
    {
        return GetDirectionToPlayer();
    }

    private void UpdateVisuals()
    {
        if (visualModel == null)
            return;

        Vector3 localVelocity = transform.InverseTransformDirection(smoothedVelocity);

        float pitch = Mathf.Clamp(localVelocity.z / Mathf.Max(moveSpeed, 0.01f), -1f, 1f) * maxTiltAngle;

        float roll = -Mathf.Clamp(localVelocity.x / Mathf.Max(moveSpeed, 0.01f), -1f, 1f) * maxTiltAngle;

        Quaternion targetRotation = Quaternion.Euler(pitch, 0f, roll) * visualStartLocalRotation;

        visualModel.localRotation = Quaternion.Slerp(visualModel.localRotation, targetRotation, tiltSmoothing * Time.deltaTime);

        float bob = Mathf.Sin(Time.time * bobFrequency + bobPhase) * bobAmplitude;

        visualModel.localPosition = visualStartLocalPosition + Vector3.up * bob;
    }
}
