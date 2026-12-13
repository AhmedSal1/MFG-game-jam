using UnityEngine;

public class Saw : Enemy
{
    [SerializeField] private float dashDistance = 6f;
    [SerializeField] private float dashSpeed = 25f;
    [SerializeField] private float dashTime = 0.6f;
    [SerializeField] private float dashCooldown = 2f;
    [SerializeField] private float playerCheckDistance = 2f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private Transform visualModel;

    private float baseDamage;
    private float windUpTimer;
    private float dashTimer;
    private float nextDashTime;
    private bool isDashing;
    private bool hasHit;
    private Vector3 dashDirection;

    protected override void Awake()
    {
        base.Awake();
        baseDamage = damage;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        windUpTimer = 0f;
        nextDashTime = 0f;
        isDashing = false;
    }

    public override void ApplyDifficulty(float difficulty, float multiplier)
    {
        base.ApplyDifficulty(difficulty, multiplier);
        damage = baseDamage * multiplier;
    }

    protected override void Move()
    {
        if (freezed) return;

        if (visualModel != null)
        {
            visualModel.Rotate(Vector3.forward, (isDashing ? 1440f : 360f) * Time.deltaTime);
        }

        if (isDashing)
        {
            Dash();
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        bool sameHeight = Mathf.Abs(toPlayer.y) < 2f;
        toPlayer.y = 0f;

        bool canDash = sameHeight && toPlayer.magnitude <= dashDistance && Time.time >= nextDashTime;

        if (windUpTimer > 0f || canDash)
            WindUp();
        else
            MoveController(GetNavMeshDirection() * moveSpeed);
    }

    private void WindUp()
    {
        MoveController(Vector3.zero);
        windUpTimer += Time.deltaTime;

        if (windUpTimer >= 0.4f)
        {
            dashDirection = GetDirectionToPlayer();
            isDashing = true;
            hasHit = false;
            windUpTimer = 0f;
            dashTimer = 0f;
        }
    }

    private void Dash()
    {
        MoveController(dashDirection * dashSpeed);
        dashTimer += Time.deltaTime;

        if (!hasHit && Vector3.Distance(transform.position, player.position) < playerCheckDistance && player.TryGetComponent(out PlayerHealth health))
        {
            health.takeDamage(damage);
            hasHit = true;
        }

        if (dashTimer >= dashTime)
        {
            isDashing = false;
            nextDashTime = Time.time + dashCooldown;
        }
    }
}