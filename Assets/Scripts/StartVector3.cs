using UnityEngine;

public class StartVector3 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        transform.rotation = Quaternion.Euler(-90, 0f, 0f);
    }
}
