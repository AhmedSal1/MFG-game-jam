using UnityEngine;

public class RefrenceManger : MonoBehaviour
{
    public static RefrenceManger Instance;

    void Awake()
    {
        Instance = this;
    }

    public LayerMask playerLayer;
}
