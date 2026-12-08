using UnityEngine;

public class UiBilboarding : MonoBehaviour
{
    [SerializeField] bool keepScale = false;

    void Update()
    {
        Transform cam = RefrenceManger.Instance.mainCam.transform; 
        transform.forward = cam.forward;
        if( keepScale )
        {
            float distance = Vector3.Distance(transform.position, cam.position);
            transform.localScale = Vector3.one * (distance * 0.06f );
        }
    }
}
