using UnityEngine;

public class Frog : Enemy
{
    [Header("Movement")]
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float directChaseDistance = 4f;

    [Header("Melee Attack")]
    [SerializeField] private float attackReach = 1f;
    [SerializeField] private float stopGap = 0.2f;
    [SerializeField] private float hitTolerance = 0.5f;
    [SerializeField] private float maxHeightDifference = 2.5f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float hitDelay = 0.2f;
    [SerializeField] private float attackInterval = 0.8f;
    [SerializeField] private float baseAttackDamage;

    [Header("Visuals")]
    [SerializeField] private Transform visualModel;
    [SerializeField] private float jumpAmount;
    [SerializeField] private float jumpDuration = 0.4f;

    private float jumpTimer;

    private Vector3 smoothedVelocity;
    private Vector3 visualStartLocalPosition;
    private Quaternion visualStartLocalRotation;

    private bool hitPending;
    private float attackStartTime;
    private float nextAttackTime;
    private float playerRadius;

    protected override void Awake()
    {
        base.Awake();

        baseAttackDamage = attackDamage;

        agent.stoppingDistance = 0f;

        if(visualModel != null)
        {
            visualStartLocalPosition = visualModel.localPosition;
            visualStartLocalRotation = visualModel.localRotation;
        }
            
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        currentHealth = maxHealth;
        smoothedVelocity = Vector3.zero;
        hitPending = false;
        attackStartTime = float.NegativeInfinity;
        nextAttackTime = 0f;
        playerRadius = -1f;
        jumpTimer = Random.Range(0f, jumpDuration);

        if (visualModel != null)
        {
            visualModel.localPosition = visualStartLocalPosition;
            visualModel.localRotation = visualStartLocalRotation;
        }
    }

    protected override void ResetStats()
    {
        base.ResetStats();

        attackDamage = baseAttackDamage;
    }

    public override void ApplyDifficulty(float difficulty, float multiplier)
    {
        base.ApplyDifficulty(difficulty, multiplier);
        attackDamage  = baseAttackDamage * multiplier;
    }

    protected override void Move()
    {
        if (playerRadius < 0f)
            playerRadius = FindRadius(player);

        Vector3 toPlayer = player.position - transform.position;
        bool sameHeight = Mathf.Abs(toPlayer.y) <= maxHeightDifference;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        float gap = distance - controller.radius * transform.lossyScale.x - playerRadius;

        Vector3 desiredVelocity = Vector3.zero;

        if(gap > stopGap || !sameHeight)
        {
            Vector3 direction = GetNavMeshDirection();

            if(direction == Vector3.zero && sameHeight && distance <= directChaseDistance)
                direction = toPlayer.normalized;

            desiredVelocity = direction * moveSpeed;
        }

        if(sameHeight && gap <= attackReach && Time.time >= nextAttackTime)
            StartAttack();

        if (hitPending && Time.time >= attackStartTime + hitDelay)
            ApplyHit(gap, sameHeight);

        smoothedVelocity = Vector3.MoveTowards(smoothedVelocity, desiredVelocity, acceleration * Time.deltaTime);

        MoveController(smoothedVelocity);

        Jump();
    }

    private void StartAttack()
    {
        hitPending = true;
        attackStartTime = Time.time;
        nextAttackTime = Time.time + attackInterval;
    }

    private void ApplyHit(float gap, bool sameHeight)
    {
        hitPending = false;

        if (sameHeight && gap <= attackReach + hitTolerance)
        {
            if(playerObj != null)
            {
                PlayerHealth health = playerObj.GetComponent<PlayerHealth>();

                if (health != null)
                {
                    health.takeDamage(attackDamage);
                }
            } 
        }
            
    }

    private void Jump()
    {
        if (visualModel == null) return;

        jumpTimer += Time.deltaTime;

        float duration = Mathf.Max(jumpDuration, 0.1f);
        float progress = Mathf.Repeat(jumpTimer / duration, 1f);
        float swing = Mathf.Sin(progress * Mathf.PI);

        visualModel.localPosition = visualStartLocalPosition + Vector3.up * (swing * jumpAmount);
    }

    private static float FindRadius(Transform target)
    {
        CharacterController controller = target.GetComponent<CharacterController>();

        if (controller != null)
            return controller.radius * controller.transform.lossyScale.x;

        return 0.5f;
    }
}
