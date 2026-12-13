using System.Collections;
using UnityEngine;

public class fireBallProjectile : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] FireGround fr;
    float damage;
    void OnEnable()
    {
        StartCoroutine(DestroyWait());
    }
    public void lunch(float speed, float scale, float damage)
    {
        transform.localScale = new Vector3(scale,scale,scale);
        rb.linearVelocity = transform.forward * speed;     

        this.damage = damage;   
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject == RefrenceManger.Instance.player.gameObject) return;
        Vector3 hitPoint = other.ClosestPoint(transform.position);
        Hit(other.gameObject,hitPoint);
    }
    void LateUpdate()
    {
        if(Physics.Raycast(transform.position,-transform.forward,out RaycastHit hit,2,~RefrenceManger.Instance.playerLayer))
        {
            Hit(hit.collider.gameObject,hit.point);
        }
    }
    void Hit(GameObject hitObject, Vector3 pointOfHit)
    {
        if ((RefrenceManger.Instance.reachableArea.value & (1 << hitObject.gameObject.layer)) > 0) return;

        if(hitObject.TryGetComponent(out Enemy enemy))
        {
            enemy.TakeDamage((int)damage);

        }
        if(ObjectPoolingManger.IsPooled(gameObject))
        {
            ObjectPoolingManger.ReturnObjectToPool(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        FireGround fire = ObjectPoolingManger.SpawnObject(fr,pointOfHit,Quaternion.identity);
        fire.lunch(damage);
        fire.transform.localScale = transform.localScale;
    }
    IEnumerator DestroyWait()
    {
        yield return new WaitForSeconds(30);
        ObjectPoolingManger.ReturnObjectToPool(gameObject);
    }
}
