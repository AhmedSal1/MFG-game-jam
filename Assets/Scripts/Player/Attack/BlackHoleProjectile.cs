using System.Collections;
using DG.Tweening;
using UnityEngine;

public class BlackHoleProjectile : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float attackCoolDown = 0.3f;
    bool canAttack;
    float damage;

    public void lunch(float duration, float speed,float size, float damage)
    {
        rb.linearVelocity = Vector3.zero;
        rb.AddForce(speed * transform.forward + (speed * 0.05f) * transform.up,ForceMode.VelocityChange);
        StartCoroutine(die(duration));
        transform.localScale = new Vector3(size,size,size);
        this.damage = damage;
        canAttack = true;
    }

    void OnTriggerStay(Collider other)
    {
        if(other.TryGetComponent<Enemy>(out Enemy enemy) && canAttack)
        {
            canAttack = false;
            enemy.TakeDamage((int)damage);
            Vector3 dir = transform.position - enemy.transform.position;
            enemy.KnockBack(damage,dir);
            Invoke(nameof(resetAttack),attackCoolDown);

            //if it bumbed it slowes down
            rb.linearVelocity *= 0.5f;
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
