using DG.Tweening;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine;
using UnityEngine.UI;

public class FireBall : MonoBehaviour
{
    [Header("Assignables")]
    [SerializeField] private VoiceCommand voiceCommand;
    [SerializeField] private GameObject playerCam;
    [SerializeField] private Transform attackPos;
    [SerializeField] private fireBallProjectile fireBallProj;
    [SerializeField] private Transform groupImage;
    [SerializeField] private Image imagePrefab;

    //FEEL
    [SerializeField] private AudioClip sfx_FireBall;
    [SerializeField] private ParticleSystem fireParticle;
    [SerializeField] private ShakeData shakeFire;

    [Header("Configration")]
    [SerializeField] private float attackCoolDown = 1;

    [SerializeField] private float maxProjectileSpeed = 20f;
    [SerializeField] private float minProjectileSpeed = 4f;
    [SerializeField] private float minProjectileScale = 0.5f;
    [SerializeField] private float maxProjectileScale = 3f;
    
    [SerializeField] private float minProjectileDamage = 10f;
    [SerializeField] private float maxProjectileDamage = 25f;

    bool canAttack;
    Image image;
    void Awake()
    {
        image = Instantiate(imagePrefab,groupImage);
    }
    void OnEnable()
    {
        image.rectTransform.localScale = Vector3.one;
        image.rectTransform.DOScale(2,0.2f);

        voiceCommand.fireBall += fire;
        canAttack = true;
    }
    void OnDisable()
    {
        image.rectTransform.localScale = new Vector2(2,2);
        image.rectTransform.DOScale(1,0.2f);

        voiceCommand.fireBall -= fire;
    }
    
    void fire(float power)
    {
        if(!canAttack) return;

        Debug.Log(power);

        //spawn the fireball
        fireBallProjectile ball = ObjectPoolingManger.SpawnObject(fireBallProj,attackPos.position,Quaternion.LookRotation(playerCam.transform.forward));

        //adjust the scale/power/speed of the fireball
        float ballScale = Mathf.Lerp(minProjectileScale, maxProjectileScale, power);
        float ballSpeed = Mathf.Lerp(maxProjectileSpeed, minProjectileSpeed, power);
        float damage = Mathf.Lerp(minProjectileDamage, maxProjectileDamage, power);

        ball.lunch(ballSpeed,ballScale,damage);

        //feel
        SoundFXManger.Instance.PlaySoundFXClip(sfx_FireBall,transform.position,1,true);
        ParticalManger.instance.PlayPartical(fireParticle,attackPos);
        CameraShakerHandler.Shake(shakeFire);

        //attack cooldown
        canAttack = false;
        image.fillAmount = 0;
        image.DOFillAmount(1,attackCoolDown);
        Invoke(nameof(resetAttack),attackCoolDown);
    }

    void resetAttack()
    {
        canAttack = true;
    }
}
