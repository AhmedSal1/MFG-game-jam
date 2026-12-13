using UnityEngine;

public class Boulder : Enemy
{
    [SerializeField] private float hoverHeight = 5f;
    [SerializeField] private float aimTime = 1f;
    [SerializeField] private float fallAcceleration = 50f;
    [SerializeField] private float explosionRadius = 2.5f;
    [SerializeField] private float explosionDamage = 15f;
    [SerializeField] private ParticleSystem explosionEffect;
    [SerializeField] private AudioClip sfx_Explosion;

    private float baseDamage;
    private float timer;
    private float fallSpeed;
    private bool isFalling;
    private bool isResting;

    protected override bool UseGravity => false;

    protected override void Awake()
    {
        base.Awake();
        baseDamage = explosionDamage;
        agent.enabled = false;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        timer = 0f;
        fallSpeed = 0f;
        isFalling = false;
        isResting = false;
    }

    public override void ApplyDifficulty(float difficulty, float multiplier)
    {
        base.ApplyDifficulty(difficulty, multiplier);
        explosionDamage = baseDamage * multiplier;
    }

    protected override void Move()
    {
        if (isResting)
        {
            Rest();
            return;
        }

        if (isFalling)
        {
            Fall();
            return;
        }

        Vector3 toTarget = player.position + Vector3.up * hoverHeight - transform.position;

        if (timer > 0f || toTarget.magnitude < 1f)
            timer += Time.deltaTime;

        if (timer < aimTime - 0.4f)
            MoveController(Vector3.ClampMagnitude(toTarget * 3f, moveSpeed));

        if (timer >= aimTime)
        {
            isFalling = true;
            timer = 0f;
        }
    }

    private void Fall()
    {
        if (freezed) return;

        timer += Time.deltaTime;
        fallSpeed += fallAcceleration * Time.deltaTime;

        CollisionFlags flags = controller.Move(Vector3.down * fallSpeed * Time.deltaTime);

        if ((flags & CollisionFlags.Below) != 0 || timer > 3f)
            Crash();
    }

    private void Crash()
    {
        if (explosionEffect != null)
            ParticalManger.instance.PlayPartical(explosionEffect, transform.position);

        SoundFXManger.Instance.PlaySoundFXClip(sfx_Explosion, transform.position, 1, true);

        if (Vector3.Distance(transform.position, player.position) < explosionRadius &&
            player.TryGetComponent(out PlayerHealth health))
        {
            health.takeDamage(explosionDamage);
        }

        isFalling = false;
        isResting = true;
        timer = 0f;
        fallSpeed = 0f;
    }

    private void Rest()
    {
        timer += Time.deltaTime;

        if (timer >= 1f)
        {
            isResting = false;
            timer = 0f;
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position,explosionRadius);
    }
}