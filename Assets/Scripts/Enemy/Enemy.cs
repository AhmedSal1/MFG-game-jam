using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public abstract class Enemy : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected float rotationSpeed;
    [SerializeField] protected int maxHealth;

    [Header("Gravity Settings")]
    [SerializeField] protected float gravityScale = -20f;

    protected int currentHealth;
    protected Transform player;
    protected CharacterController controller;

    private float verticalVelocity;

    // if the enemy should be affected by gravity, this can be overridden in derived classes
    protected virtual bool UseGravity => true;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;
        controller = GetComponent<CharacterController>();
    }

    protected virtual void OnEnable()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogError($"{name}: no object found");
    }

    protected virtual void Update()
    {
        if(player == null)
            return;

        Move();
    }

    // Method to handle movement towards the player

    protected virtual void Move()
    {
        MoveController(GetDirectionToPlayer() * moveSpeed);
    }

    protected void MoveController(Vector3 horizontalVelocity)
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

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        RotateTowardsPlayer();
    }

    protected void RotateTowardsPlayer()
    {
        Vector3 direction = GetDirectionToPlayer();
        if (direction == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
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
        currentHealth -= damage;
        if (currentHealth <= 0)
            Die();
    }

    // Method to handle enemy death

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}
