using System.Collections;
using DG.Tweening;
using FirstGearGames.SmoothCameraShaker;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public Button DieButton;
    public GameObject dieObject;

    public float hpReagen = 0;
    [SerializeField] private float maxHealth;
    [SerializeField] private AudioClip playerHit;
    [SerializeField] private AudioClip aegisHit;
    [SerializeField] private ShakeData hitShake;
    [SerializeField] private Image Bar;
    [SerializeField] TextMeshProUGUI healthText;
    
    float DamageReduction = 0;
    private float currHealth;
    bool cangethit;
    void Start()
    {
        cangethit = true;
        currHealth = maxHealth;
        StartCoroutine(updateTheHealthBar());

        Time.timeScale = 1;
    }
    private void Update()
    {
        healthText.text = (int)currHealth + " / " + (int)maxHealth;
        if (currHealth < maxHealth && currHealth > 0f)
        {
            float hpPerSecond = hpReagen / 60f;
            currHealth = Mathf.Min(currHealth + (hpPerSecond * Time.deltaTime), maxHealth);
        }
    }
    IEnumerator updateTheHealthBar()
    {
        while(true)
        {
            Bar.DOFillAmount(currHealth / maxHealth,0.5f);
            yield return new WaitForSeconds(5f);
        }
    }
    public void takeDamage(float damage)
    {
        if(!cangethit) return;
        cangethit =false;
        Invoke(nameof(resetHit),0.05f);
        DamageReduction = Mathf.Clamp01(DamageReduction);
        damage *= (1 - DamageReduction);
        currHealth -= damage;
        
        SoundFXManger.Instance.PlaySoundFXClip(playerHit,transform.position,1,true);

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
        dieObject.SetActive(true);
        PauseMenu.Instance.Pause(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResetScene()
    {
        //dieObject.SetActive(false);
        ScreenFader.instance.loadLevel(SceneManager.GetActiveScene().buildIndex);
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
    public void increaseHp(float addedHp)
    {
        maxHealth += addedHp;
        Bar.DOFillAmount(currHealth / maxHealth,0.5f);
    }
}
