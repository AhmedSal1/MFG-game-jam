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
    bool canAttack;
    float damage;
    float knockBack;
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
        canAttack = true;
    }
    void FixedUpdate()
    {
        //goes up yes yes yes
        rb.AddForce(speedUp * transform.up,ForceMode.Acceleration);
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<Enemy>(out Enemy enemy) && canAttack)
        {
            canAttack = false;
            enemy.TakeDamage((int)damage);
            Vector3 dir = enemy.gameObject.transform.position - transform.position;
            dir.y = 0.75f;
            enemy.KnockBack(knockBack,dir);
            Invoke(nameof(resetAttack),attackCoolDown);

            //if it bumbed it bounces
            Vector3 bounceDir = (transform.position - enemy.transform.position).normalized;
            bounceDir.y = 0f;
            rb.linearVelocity = (bounceDir * bounceForce) + (Vector3.up * bounceUpwardForce);
        }
    }
    void resetAttack()
    {
        canAttack = true;
    }
    IEnumerator die(float duration)
    {
        yield return new WaitForSeconds(duration);
        transform.DOScale(0,0.3f).OnComplete(()=> {ObjectPoolingManger.ReturnObjectToPool(gameObject);});
    }
}
