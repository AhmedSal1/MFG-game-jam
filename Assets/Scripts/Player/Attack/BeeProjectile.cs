using UnityEngine;

public class BeeProjectile : MonoBehaviour
{
    [SerializeField] private float force;
    [SerializeField] private float wobble = 5f;
    [SerializeField] private float lifeTime = 10f;
    [SerializeField] private float searchRange = 20f;
    [SerializeField] private float wanderAmount = 2f;
    [SerializeField] private float maxRange = 15f;
    Vector3 startPos;
    GameObject target;
    Collider targetCol;
    float maxSpeed;
    float damage;
    float timer;
    float seed;
    float searchTimer;
    Rigidbody rb;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void lunch(GameObject target, float speed, float damage, float scale)
    {
        setTarget(target);
        this.damage = damage;   
        maxSpeed = speed;
        timer = lifeTime;
        searchTimer = 0;
        startPos = transform.position;
        seed = Random.value * 100f;
        transform.localScale = new Vector3(scale,scale,scale);
        rb.linearVelocity = transform.forward * speed * 0.5f;
    }
    void setTarget(GameObject newTarget)
    {
        target = newTarget;
        targetCol = newTarget ? newTarget.GetComponent<Collider>() : null;
    }
    void FixedUpdate()
    {
        timer -= Time.fixedDeltaTime;
        if(timer <= 0)
        {
            die();
            return;
        }

        if(!target || !target.activeInHierarchy)
        {
            setTarget(null);
            searchTimer -= Time.fixedDeltaTime;
            if(searchTimer <= 0)
            {
                searchTimer = 0.25f;
                setTarget(findTarget());
            }
        }

        Vector3 desiredVel;
        if(target && target.activeInHierarchy)
        {
            var aimPoint = targetCol ? targetCol.bounds.center : target.transform.position;
            var toTarget = aimPoint - transform.position;
            var aimDir = toTarget.normalized;

            var noise = Mathf.PerlinNoise(seed, Time.time * 3f) - 0.5f;
            var close = Mathf.Clamp01(toTarget.magnitude / 5f);
            var wobbleVec = transform.right * noise * wobble * close;

            desiredVel = aimDir * maxSpeed + wobbleVec;
        }
        else
        {
            var t = Time.time * 1.5f;
            var randomDir = new Vector3(Mathf.PerlinNoise(seed, t) - 0.5f,Mathf.PerlinNoise(seed + 10f, t) - 0.5f,Mathf.PerlinNoise(seed + 20f, t) - 0.5f);

            var wanderDir = (transform.forward + randomDir * wanderAmount).normalized;

            var toStart = startPos - transform.position;
            var outside = Mathf.Clamp01((toStart.magnitude - maxRange * 0.7f) / (maxRange * 0.3f));
            wanderDir = Vector3.Lerp(wanderDir, toStart.normalized, outside).normalized;

            desiredVel = wanderDir * maxSpeed * 0.5f;
        }

        var vel = rb.linearVelocity;
        var steer = Vector3.ClampMagnitude(desiredVel - vel, force);
        rb.AddForce(steer,ForceMode.Acceleration);

        if(rb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        if(vel.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(vel.normalized);
        }
    }
    GameObject findTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, searchRange);
        GameObject closest = null;
        float closestDist = Mathf.Infinity;

        foreach (var hit in hits)
        {
            var enemy = hit.GetComponentInParent<Enemy>();
            if(enemy == null) continue;

            float dist = (enemy.transform.position - transform.position).sqrMagnitude;
            if(dist < closestDist)
            {
                closestDist = dist;
                closest = enemy.gameObject;
            }
        }
        return closest;
    }
    void OnTriggerEnter(Collider other)
    {
        var enemy = other.GetComponentInParent<Enemy>();
        if(enemy != null)
        {
            enemy.TakeDamage((int)damage);
            enemy.modAdd.AddModifier(enemy.mods,enemy.modAdd.AssignModifier(modifier.Poison));
            die();
        }
    }
    void die()
    {
        ObjectPoolingManger.ReturnObjectToPool(gameObject);
    }
}