using DG.Tweening;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private AudioClip playerHit;
    [SerializeField] private ShakeData hitShake;
    [SerializeField] private Image Bar;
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
        Bar.DOFillAmount(currHealth / maxHealth,0.5f);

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
