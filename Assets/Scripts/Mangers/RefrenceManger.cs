using TMPro;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class RefrenceManger : MonoBehaviour
{
    public static RefrenceManger Instance;

    void Awake()
    {
        Instance = this;

        player = GameObject.FindGameObjectWithTag("Player");
        mainCam = Camera.main.gameObject;
    }

    public GameObject player;
    public GameObject mainCam;

    public LayerMask playerLayer;
    public LayerMask enemyLayer;
    public LayerMask groundLayer;
    public LayerMask reachableArea;

    public TextMeshProUGUI chest;
}
