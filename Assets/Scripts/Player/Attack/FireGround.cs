using System.Collections;
using DG.Tweening;
using UnityEngine;

public class FireGround : MonoBehaviour
{
    [SerializeField] private float coolDown = 0.566667f;
    
    //yes its pi
    [SerializeField] private float duration = 3.1415926535897932384626433832795028841971f;
    bool canAttack = true;
    float damage;
    public void lunch(float damage)
    {
        this.damage = damage;
        canAttack = true;
        Invoke(nameof(death),duration);
    }
    void OnTriggerStay(Collider other)
    {
        if(other.TryGetComponent<Enemy>(out Enemy enemy) && canAttack)
        {
            canAttack = false;
            enemy.TakeDamage((int)(damage * 0.5f));
            Invoke(nameof(resetAttack),coolDown);
        }
    }
    void resetAttack()
    {
        canAttack = true;
    }
    void death()
    {
        transform.DOScale(0,0.5f).OnComplete(()=> {ObjectPoolingManger.ReturnObjectToPool(gameObject);});
    }
}
