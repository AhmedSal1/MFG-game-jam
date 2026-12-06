using UnityEditor.Callbacks;
using UnityEngine;

public class fireballt : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    void Start()
    {
        rb.linearVelocity = new Vector2(4,0);        
    }
}
