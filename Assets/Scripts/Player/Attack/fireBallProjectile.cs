using Unity.VisualScripting;
using UnityEngine;

public class fireBallProjectile : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    float damage;

    public void lunch(float speed, float scale, float damage)
    {
        transform.localScale = new Vector3(scale,scale,scale);
        rb.linearVelocity = transform.forward * speed;     

        this.damage = damage;   
    }

    void OnTriggerEnter(Collider other)
    {
        Hit(other.gameObject);
    }
    void LateUpdate()
    {
        if(Physics.Raycast(transform.position,-transform.forward,out RaycastHit hit,2))
        {
            Hit(hit.collider.gameObject);
        }
    }
    void Hit(GameObject hitObject)
    {
        if(hitObject.TryGetComponent(out Enemy enemy))
        {
            enemy.TakeDamage((int)damage);

            if(ObjectPoolingManger.IsPooled(gameObject))
            {
                ObjectPoolingManger.ReturnObjectToPool(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
