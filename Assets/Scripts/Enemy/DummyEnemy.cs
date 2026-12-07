using UnityEngine;

public class DummyEnemy : Enemy
{
    [Header("Dummy")]
    [Tooltip("Se false il dummy non muore mai (utile per testare i danni).")]
    [SerializeField] private bool canDie = false;

    protected override void Move()
    {
        MoveController(Vector3.zero);

        Vector3 direction = player.position - transform.position;
        if (direction != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(direction.normalized);
    }

    protected override void Die()
    {
        if (canDie)
            base.Die();
        else
            currentHealth = maxHealth;
    }
}
