using DG.Tweening;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth;
    [SerializeField] private AudioClip playerHit;
    [SerializeField] private AudioClip aegisHit;
    [SerializeField] private ShakeData hitShake;
    [SerializeField] private Image Bar;
    
    float DamageReduction = 0;
    private float currHealth;
    bool cangethit;
    void Start()
    {
        cangethit = true;
        currHealth = maxHealth;
    }
    public void takeDamage(float damage)
    {
        if(!cangethit) return;
        cangethit =false;
        Invoke(nameof(resetHit),0.05f);
        DamageReduction = Mathf.Clamp01(DamageReduction);
        damage *= (1 - DamageReduction);
        currHealth -= damage;
        if(DamageReduction == 0)
        {
            SoundFXManger.Instance.PlaySoundFXClip(playerHit,transform.position,1,true);
        }
        else
        {
            SoundFXManger.Instance.PlaySoundFXClip(aegisHit,transform.position,1,true);
        }
        CameraShakerHandler.Shake(hitShake);
        Bar.DOFillAmount(currHealth / maxHealth,0.5f);

        if(currHealth <= 0)
        {
            die();
        }
    }
    void resetHit()
    {
        cangethit = true;
    }
    void die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void damageReduction(float damageReducion, float duration)
    {
        DamageReduction = damageReducion;
        Invoke(nameof(resetDamageReduction), duration);
    }
    void resetDamageReduction()
    {
        DamageReduction = 0;
    }
}
