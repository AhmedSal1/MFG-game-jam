using UnityEngine;

public class FireBallTEST : MonoBehaviour
{
    [SerializeField] GameObject fireball;
    public void fire()
    {
        Instantiate(fireball,transform.position,Quaternion.identity);
    }
}
