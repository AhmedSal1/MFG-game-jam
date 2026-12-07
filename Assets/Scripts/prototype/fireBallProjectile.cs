using UnityEditor.Callbacks;
using UnityEngine;

public class fireBallProjectile : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    public void lunch(float speed, float scale)
    {
        transform.localScale = new Vector3(scale,scale,scale);
        rb.linearVelocity = transform.forward * speed;        
    }
}
