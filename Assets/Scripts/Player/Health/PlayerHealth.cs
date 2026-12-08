using FirstGearGames.SmoothCameraShaker;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private AudioClip playerHit;
    [SerializeField] private ShakeData hitShake;
    private float currHealth;
    void Start()
    {
        currHealth = maxHealth;
    }
    public void takeDamage(float damage)
    {
        currHealth -= damage;
        SoundFXManger.Instance.PlaySoundFXClip(playerHit,transform.position,1,true);
        CameraShakerHandler.Shake(hitShake);

        if(currHealth <= 0)
        {
            die();
        }
    }
    void die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
