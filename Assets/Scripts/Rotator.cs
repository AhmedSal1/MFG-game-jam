using UnityEngine;

public class Rotator : MonoBehaviour
{
    [SerializeField] float speedX;
    [SerializeField] float speedY;
    [SerializeField] float speedZ;
    private void FixedUpdate()
    {
        spin();
    }

    void spin()
    {
        transform.Rotate(speedX, speedY, speedZ);
    }
}
