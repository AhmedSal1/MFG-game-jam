using UnityEngine;

public class Phantom : Enemy
{
    [SerializeField] private float hoverHeight = 6f;
    [SerializeField] private float circleRadius = 5f;
    [SerializeField] private float circleTime = 3f;
    [SerializeField] private float diveSpeed = 14f;
    [SerializeField] private float damage = 10f;
    [SerializeField] private Animator anim;
    [SerializeField] private RuntimeAnimatorController[] animCont;
    private float baseDamage;
    private float timer;
    private float angle;
    private bool isDiving;
    private Vector3 diveDirection;

    protected override bool UseGravity => false;

    protected override void Awake()
    {
        base.Awake();
        baseDamage = damage;
        agent.enabled = false;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        timer = 0f;
        isDiving = false;

        anim.runtimeAnimatorController = animCont[Random.Range(0,animCont.Length)];

        //gettig a random value from a cirlc like 
        angle = Random.value * Mathf.PI * 2f;
    }

    public override void ApplyDifficulty(float difficulty, float multiplier)
    {
        base.ApplyDifficulty(difficulty, multiplier);
        damage = baseDamage * multiplier;
    }

    protected override void Move()
    {
        if (freezed) return;

        timer += Time.deltaTime;

        if (isDiving)
            {Dive();}
        else
            {Circle();}
    }

    private void Circle()
    {
        angle += 1.5f * Time.deltaTime;

        //idk what all this means tbh i just stole it 
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * circleRadius;
        Vector3 target = player.position + offset + Vector3.up * hoverHeight;

        MoveController(Vector3.ClampMagnitude((target - transform.position) * 3f, moveSpeed));

        if (timer >= circleTime)
        {
            diveDirection = (player.position + Vector3.up - transform.position).normalized;
            isDiving = true;
            timer = 0f;
        }
    }

    private void Dive()
    {
        MoveController(diveDirection * diveSpeed);

        bool hitPlayer = Vector3.Distance(transform.position, player.position + Vector3.up) < 1.5f;

        if (hitPlayer && player.TryGetComponent(out PlayerHealth health))
            health.takeDamage(damage);

        bool hitGround = (controller.collisionFlags & CollisionFlags.Below) != 0;

        if (hitPlayer || hitGround || timer >= 1.5f)
        {
            isDiving = false;
            timer = 0f;
        }
    }
}