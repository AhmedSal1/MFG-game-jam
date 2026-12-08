using DG.Tweening;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine;
using UnityEngine.UI;

public class Lightning : MonoBehaviour
{
    [Header("Assignables")]
    [SerializeField] private VoiceCommand voiceCommand;
    [SerializeField] private GameObject playerCam;
    [SerializeField] private Transform groupImage;
    [SerializeField] private Image imagePrefab;

    //FEEL
    [SerializeField] private AudioClip sfx_Lightning;
    [SerializeField] private ParticleSystem lightningParticle;
    [SerializeField] private ParticleSystem lightningHitParticle;
    [SerializeField] private ShakeData shake;

    [Header("Configration")]
    [SerializeField] private float minAttackCoolDown = 0.5f;
    [SerializeField] private float maxAttackCoolDown = 3f;
    [SerializeField] private float minLightningRange = 25f;
    [SerializeField] private float maxLightningRange = 55f;
    
    [SerializeField] private float minLightningDamage = 6f;
    [SerializeField] private float maxLightningamage = 15f;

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

        voiceCommand.thunder += fire;
        canAttack = true;
    }
    void OnDisable()
    {
        image.rectTransform.localScale = new Vector2(2,2);
        image.rectTransform.DOScale(1,0.2f);

        voiceCommand.thunder -= fire;
    }
    
    void fire(float power)
    {
        if(!canAttack) return;

        //adjust the scale/power/speed of the fireball
        float Range = Mathf.Lerp(minLightningRange, maxLightningRange, power);
        float CoolDown = Mathf.Lerp(maxAttackCoolDown, minAttackCoolDown, power);
        float size = Mathf.Lerp(1, 10, power);
        float damage = Mathf.Lerp(minLightningDamage, maxLightningamage, power);

        var main = lightningParticle.main; 

        //raycast
        if(Physics.SphereCast(playerCam.transform.position,1,playerCam.transform.forward,out RaycastHit hit,Range,~RefrenceManger.Instance.playerLayer))
        {
            if(hit.collider.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.TakeDamage((int)damage);
            }
            ParticalManger.instance.PlayPartical(lightningHitParticle,hit.point);
            main.startSpeed = hit.distance;
        }
        else
        {
            main.startSpeed = Range;
        }

        //feel
        SoundFXManger.Instance.PlaySoundFXClip(sfx_Lightning,transform.position,1,true);
        
        main.startSize = size;
        lightningParticle.Play();

        CameraShakerHandler.Shake(shake);

        //attack cooldown
        canAttack = false;
        image.fillAmount = 0;
        image.DOFillAmount(1,CoolDown);
        Invoke(nameof(resetAttack),CoolDown);
    }

    void resetAttack()
    {
        canAttack = true;
    }
}
