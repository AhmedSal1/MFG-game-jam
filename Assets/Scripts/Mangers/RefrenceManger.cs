using UnityEngine;

[DefaultExecutionOrder(-50)]
public class RefrenceManger : MonoBehaviour
{
    public static RefrenceManger Instance;

    void Awake()
    {
        Instance = this;

        player = GameObject.FindGameObjectWithTag("Player");
    }

    public GameObject player;

    public LayerMask playerLayer;
}
