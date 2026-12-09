using UnityEngine;

public class WalikingEnemyShooter : Enemy
{
    [Header("Movement")]
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float directChaseDistance = 12f;
    [SerializeField] private float maxHeightDifference = 2.5f;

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
    [SerializeField] private float recoilDistance = 0.15f;
    [SerializeField] private float recoilDuration = 0.15f;

    private Vector3 visualStartLocalPos;
    private Vector3 smoothedVelocity;

    private float baseProjectileDamage;
    private float nextShotTime;
    private float aimTimer;
    private float lastShotTime;

    protected override bool UseGravity => true;

    protected override void Awake()
    {
        base.Awake();

        baseProjectileDamage = projectileDamage;

        agent.stoppingDistance = 0f;

        if (visualModel != null)
            visualStartLocalPos = visualModel.localPosition;
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        currentHealth = maxHealth;
        smoothedVelocity = Vector3.zero;
        nextShotTime = 0f;
        aimTimer = 0f;
        lastShotTime = float.NegativeInfinity;

        if (visualModel != null)
            visualModel.localPosition = visualStartLocalPos;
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

    protected override void Move()
    {
        Vector3 toPlayer = player.position - transform.position;
        bool sameHeight = Mathf.Abs(toPlayer.y) <= maxHeightDifference;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        Vector3 desiredVelocity = GetDesiredVelocity(toPlayer, distance, sameHeight);

        smoothedVelocity = Vector3.MoveTowards(smoothedVelocity, desiredVelocity, acceleration * Time.deltaTime);

        MoveController(smoothedVelocity);

        HandleShooting(distance);

        UpdateVisuals();
    }

    private Vector3 GetDesiredVelocity(Vector3 toPlayer, float distance, bool sameHeight)
    {
        float distanceError = distance - optimalDistance;

        if (sameHeight && Mathf.Abs(distanceError) <= distanceTolerance)
            return Vector3.zero;

        if (sameHeight && distanceError < 0f)
            return -toPlayer.normalized * moveSpeed * GetSpeedFactor(distanceError);

        Vector3 direction = GetNavMeshDirection();

        if (direction == Vector3.zero && sameHeight && distance <= directChaseDistance)
            direction = toPlayer.normalized;

        float speedFactor = sameHeight ? GetSpeedFactor(distanceError) : 1f;

        return direction * moveSpeed * speedFactor;
    }

    private float GetSpeedFactor(float distanceError)
    {
        return Mathf.Clamp01((Mathf.Abs(distanceError) - distanceTolerance) / Mathf.Max(optimalDistance, 0.01f));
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
        if (projectile == null) return;

        GameObject bullet = ObjectPoolingManger.SpawnObject(projectile, shootingPoint.position, Quaternion.LookRotation(direction));
        bullet.transform.localScale = projectile.transform.localScale * projectileScale;

        EnemyProjectile projectileComponent = bullet.GetComponent<EnemyProjectile>();

        if (projectileComponent != null)
        {
            projectileComponent.Initialize(projectileSpeed, projectileDamage);
            lastShotTime = Time.time;
        }
        else
        {
            Debug.LogWarning($"{name}: Projectile has no EnemyProjectile component.");
            Destroy(bullet);
        }
    }

    protected override Vector3 GetLookDirection(Vector3 horizontalVelocity)
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;

        if (toPlayer.magnitude <= attackRange)
            return toPlayer.normalized;

        return base.GetLookDirection(horizontalVelocity);
    }

    private void UpdateVisuals()
    {
        if (visualModel == null) return;

        float progress = Mathf.Clamp01((Time.time - lastShotTime) / Mathf.Max(recoilDuration, 0.01f));
        float recoil = Mathf.Clamp01(Mathf.Sin(progress * Mathf.PI)) * recoilDistance;

        visualModel.localPosition = visualStartLocalPos + Vector3.back * recoil;
    }
}