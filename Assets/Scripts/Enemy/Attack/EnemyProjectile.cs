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

    private void Start()
    {
        Destroy(gameObject, lifeTime);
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

        bool isPlayer = other.transform.IsChildOf(RefrenceManger.Instance.player.transform);

        if (!isPlayer && other.isTrigger) return;

        hasHit = true;

        if (isPlayer && DataManager.Instance != null)
            DataManager.Instance.Health = Mathf.Max(0f, DataManager.Instance.Health - damage);

        Destroy(gameObject);
    }
}
