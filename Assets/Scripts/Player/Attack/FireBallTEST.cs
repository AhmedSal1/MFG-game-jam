using UnityEngine;

public class FireBallTEST : MonoBehaviour
{
    [SerializeField] GameObject fireball;
    [SerializeField] GameObject camera;
    public void fire()
    {
        Instantiate(fireball,transform.position,Quaternion.LookRotation(camera.transform.forward));
    }
}
