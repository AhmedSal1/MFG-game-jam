using UnityEngine;

public class FreezeProjectile : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    float damage;
    float scale;

    public void lunch(float speed, float scale, float damage)
    {
        transform.localScale = new Vector3(scale,scale,scale);
        rb.linearVelocity = transform.forward * speed;     

        this.damage = damage;
        this.scale = scale * 10;
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject == RefrenceManger.Instance.player.gameObject)
        return;

        Hit();
    }
    void LateUpdate()
    {
        if(Physics.Raycast(transform.position,-transform.forward,out RaycastHit hit,2,RefrenceManger.Instance.enemyLayer))
        {
            Hit();
        }
    }
    void Hit()
    {
        RaycastHit[] hits = Physics.SphereCastAll(transform.position,scale,Vector3.forward,0);
        foreach (var hit in hits)
        {
            if(hit.collider.TryGetComponent(out Enemy enemy))
            {
                enemy.TakeDamage((int)damage);
                enemy.modAdd.AddModifier(enemy.mods,enemy.modAdd.AssignModifier(modifier.Freeze));

            }
        }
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
