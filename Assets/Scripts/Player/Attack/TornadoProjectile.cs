using System.Collections;
using DG.Tweening;
using UnityEngine;

public class TornadoProjectile : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float attackCoolDown = 0.6f;
    [SerializeField] private float bounceForce = 10f;
    [SerializeField] private float bounceUpwardForce = 5f;
    [SerializeField] float speedUp = 5;
    [SerializeField] float bounceRange = 8f;
    [SerializeField] LayerMask enemyLayer;
    float damage;
    float knockBack;
    Enemy lastEnemy;
    float lastHitTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void lunch(float duration, float speed,float size, float damage,float knockBack)
    {
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(speed * transform.forward,ForceMode.VelocityChange);
        StartCoroutine(die(duration));
        transform.localScale = new Vector3(size,size,size);
        this.damage = damage;
        this.knockBack = knockBack;
        lastEnemy = null;
    }
    void FixedUpdate()
    {
        //goes up yes yes yes
        rb.AddForce(speedUp * transform.up,ForceMode.Acceleration);
    }
    void OnTriggerEnter(Collider other)
    {
        if(!other.TryGetComponent<Enemy>(out Enemy enemy)) return;
        //dont go after the same enemy
        if(enemy == lastEnemy && Time.time - lastHitTime < attackCoolDown) return;

        lastEnemy = enemy;
        lastHitTime = Time.time;

        enemy.TakeDamage((int)damage);
        Vector3 dir = enemy.transform.position - transform.position;
        dir.y = 0.75f;
        enemy.KnockBack(knockBack,dir);

        bounce(enemy);
    }
    void bounce(Enemy hit)
    {
        Collider target = null;
        float closest = Mathf.Infinity;

        foreach(Collider col in Physics.OverlapSphere(transform.position,bounceRange,enemyLayer))
        {
            if(!col.TryGetComponent<Enemy>(out Enemy e) || e == hit) continue;

            float dist = Vector3.Distance(transform.position,col.transform.position);
            if(dist < closest)
            {
                closest = dist;
                target = col;
            }
        }

        //if no enemys
        if(target == null)
        {
            Vector3 away = transform.position - hit.transform.position;
            away.y = 0f;
            rb.linearVelocity = away.normalized * bounceForce + Vector3.up * bounceUpwardForce;
            return;
        }

        Vector3 toTarget = target.bounds.center - transform.position;
        float time = Mathf.Max(new Vector2(toTarget.x,toTarget.z).magnitude / bounceForce, 0.1f);
        float up = speedUp + (rb.useGravity ? Physics.gravity.y : 0f);

        Vector3 vel = toTarget / time;
        vel.y -= 0.5f * up * time;
        rb.linearVelocity = vel;
    }
    IEnumerator die(float duration)
    {
        yield return new WaitForSeconds(duration);
        transform.DOScale(0,0.3f).OnComplete(()=> {ObjectPoolingManger.ReturnObjectToPool(gameObject);});
    }
}