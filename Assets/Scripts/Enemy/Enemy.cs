using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(CharacterController))]
public abstract class Enemy : MonoBehaviour, IDifficultyScalable
{
    [Header("Enemy Stats")]
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected float rotationSpeed;
    [SerializeField] protected bool cylinderRot = true;
    [SerializeField] protected int maxHealth;
    [SerializeField] protected ParticleSystem deathParticle;
    [HideInInspector] public EnemyModifierAdd modAdd;
    [HideInInspector] public EnemyModfiers mods;

    [Header("Difficulty Scaling")]
    [SerializeField] protected float healthGrowth = 10f;
    [SerializeField] protected float damageGrowth = 5f;

    [Header("Gravity Settings")]
    [SerializeField] protected float gravityScale = -20f;

    [Header("NavMesh settings")]
    [SerializeField] protected float stoppingDistance = 1.5f;
    [SerializeField] protected float pathUpdateInterval = 0.2f;

    [Header("Rewards")]
    [SerializeField] protected int coinReward = 5;
    [SerializeField] protected float expReward;
    [SerializeField] protected GameObject xpOrb;

    //knmockcbabck
    private Vector3 knockbackVelocity;
    protected bool IsKnockedBack => knockbackVelocity.sqrMagnitude > 0.25f;

    public event Action<Enemy> onDeath;
    protected bool isDead;

    public event Action onHit;

    protected int baseMaxHealth;
    protected float damageMultipliers { get; private set; } = 1f;
    protected int currentHealth;
    protected GameObject playerObj;
    protected Transform player;
    protected CharacterController controller;
    protected NavMeshAgent agent;

    private float verticalVelocity;
    private float nextPathUpdateTime;

    // if the enemy should be affected by gravity, this can be overridden in derived classes
    protected virtual bool UseGravity => true;
    public bool freezed = false;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        baseMaxHealth = maxHealth;
        controller = GetComponent<CharacterController>();
        agent = GetComponent<NavMeshAgent>();
        modAdd = GetComponent<EnemyModifierAdd>();
        mods = GetComponent<EnemyModfiers>();

        agent.updatePosition = false;
        agent.updateRotation = false;
        agent.speed = moveSpeed;
        agent.stoppingDistance = stoppingDistance;
    }

    protected virtual void OnEnable()
    {
        FindPlayer();
        FindPlayerObj();
        isDead = false;
        currentHealth = maxHealth;
        freezed = false;
        knockbackVelocity = Vector3.zero;
        verticalVelocity = 0f;
    }

    protected virtual void ResetStats()
    {
        damageMultipliers = 1f;
        maxHealth = baseMaxHealth;
        currentHealth = maxHealth;
    }

    public virtual void ApplyDifficulty(float difficulty, float multiplier)
    {
        float growth = Mathf.Max(0f, difficulty * multiplier);

        maxHealth = Mathf.Max(1, Mathf.RoundToInt(baseMaxHealth + (growth * healthGrowth)));
        currentHealth = maxHealth;

        damageMultipliers = growth * damageGrowth;
    }

    private void FindPlayer()
    {
        GameObject playerObj = RefrenceManger.Instance.player;

        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogError($"{name}: no object found");
    }

    private void FindPlayerObj()
    {
        playerObj = RefrenceManger.Instance.player;
    }

    protected virtual void Update()
    {
        if(player == null)
        {
            FindPlayer();
            if(player == null) 
                return;
        }

        if (IsKnockedBack)
            ApplyKnockback();
        else
            Move();
    }

    // Method to handle movement towards the player

    protected virtual void Move()
    {
        MoveController(GetNavMeshDirection() * moveSpeed);
    }

    protected Vector3 GetNavMeshDirection()
    {
        if(!agent.isOnNavMesh)
            return Vector3.zero;

        if(Time.time >= nextPathUpdateTime)
        {
            agent.SetDestination(player.position);
            nextPathUpdateTime = Time.time + pathUpdateInterval;
        }

        Vector3 direction = agent.desiredVelocity;
        direction.y = 0f;
        return direction.normalized;
    }

    protected void MoveController(Vector3 horizontalVelocity)
    {
        Vector3 lookDirection;

        if (cylinderRot)
        {
            lookDirection = horizontalVelocity;
            lookDirection.y = 0f;
        }
        else
        {
            lookDirection = player.position - transform.position;
        }

        if (lookDirection.sqrMagnitude < 0.01f)
            lookDirection = cylinderRot ? GetDirectionToPlayer() : player.position - transform.position;

        RotateTowards(lookDirection);
        
        if(freezed) return;

        if (UseGravity)
        {
            if (controller.isGrounded && verticalVelocity > 0)
                verticalVelocity = -2f;
            verticalVelocity += gravityScale * Time.deltaTime;
        }
        else
        {
            verticalVelocity = 0;
        }

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        if(agent.isOnNavMesh)
            agent.nextPosition = transform.position;


    }

    protected void RotateTowards(Vector3 direction)
    {
        if(direction == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    protected virtual Vector3 GetLookDirection(Vector3 horizontalVelocity)
    {
        Vector3 lookDirection = horizontalVelocity;
        lookDirection.y = 0;

        if (lookDirection.sqrMagnitude < 0.01f)
            lookDirection = GetDirectionToPlayer();

        return lookDirection;
    }

    // normalized direction to the player
    protected Vector3 GetDirectionToPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0; // Ignore vertical difference
        return direction.normalized;
    }

    // Method to handle taking damage
    public virtual void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        onHit?.Invoke();
        DamagePopUpGenerator.instance.CreatePopUp(transform.position,damage.ToString(),Color.white);
        if (currentHealth <= 0)
            Die();
    }

    //knockack
    public virtual void KnockBack(float force,Vector3 dir)
    {
        if (isDead) return;
        
        dir.y = 0f;
        knockbackVelocity = dir.normalized * force;
    }
    private void ApplyKnockback()
    {
        if (UseGravity)
        {
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity += gravityScale * Time.deltaTime;
        }
        else
        {
            verticalVelocity = 0f;
        }

        controller.Move((knockbackVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);
        knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, 6 * Time.deltaTime);

        if (agent.isOnNavMesh)
        {
            agent.nextPosition = transform.position;
        }
    }

    // Method to handle enemy death

    protected virtual void Die(bool killedByPlayer = true)
    {
        if (isDead) return;
        isDead = true;

        if (killedByPlayer && DataManager.Instance != null)
        {
            DataManager.Instance.AddCoin(coinReward);
            DataManager.Instance.addExp(expReward);
            DataManager.Instance.AddKill();
            ObjectPoolingManger.SpawnObject(xpOrb,transform.position,Quaternion.identity);
        }

        onDeath?.Invoke(this);

        if (ObjectPoolingManger.IsPooled(gameObject))
            ObjectPoolingManger.ReturnObjectToPool(gameObject);
        else
            Destroy(gameObject);

        ParticalManger.instance.PlayPartical(deathParticle, transform.position);
    }
}
