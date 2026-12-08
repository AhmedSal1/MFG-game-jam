using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float damage = 10f;
    [SerializeField] private float lifeTime = 5f;

    private Rigidbody rb;
    private bool hasHit;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        StartCoroutine(destroyWait(lifeTime));
    }

    public void Initialize(float speed, float damage)
    {
        this.damage = damage;

        rb.linearVelocity = transform.forward * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        if (other.GetComponentInParent<Enemy>() != null) return;
        if(other.TryGetComponent<PlayerHealth>(out PlayerHealth health))
        {
            health.takeDamage(damage);
        }

        ObjectPoolingManger.ReturnObjectToPool(gameObject);
    }
    IEnumerator destroyWait(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        ObjectPoolingManger.ReturnObjectToPool(gameObject);
    }
}

