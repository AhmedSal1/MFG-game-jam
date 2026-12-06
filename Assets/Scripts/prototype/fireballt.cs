using UnityEditor.Callbacks;
using UnityEngine;

public class fireballt : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    void Start()
    {
        rb.linearVelocity = transform.forward * 5;        
    }
}
