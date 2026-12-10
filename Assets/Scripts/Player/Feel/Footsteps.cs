using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Footsteps : MonoBehaviour
{
    [SerializeField] AudioClip[] footStepsSfx;
    [SerializeField] float soundDellay = 0.25f;
    [SerializeField] PlayerMovement playerMovement;

    
    void OnEnable()
    {
        StartCoroutine(playFootSteps());
    }
    IEnumerator playFootSteps()
    {
        while (true)
        {
            if (InputManger.Movement.magnitude > 0.05f && playerMovement.grounded && !playerMovement.crouching)
            {
                SoundFXManger.Instance.PlaySoundFXClip(footStepsSfx[Random.Range(0, footStepsSfx.Length)],transform.position, 0.4f, true);
                float dellay = soundDellay + Random.Range(0.05f,0.1f);
                yield return new WaitForSeconds(soundDellay);
            }
            else
            {
                yield return null; 
            }
        }
    }
}
