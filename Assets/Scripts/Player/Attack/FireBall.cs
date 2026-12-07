using FirstGearGames.SmoothCameraShaker;
using Unity.VisualScripting;
using UnityEngine;

public class FireBall : MonoBehaviour
{
    [Header("Assignables")]
    [SerializeField] private VoiceCommand voiceCommand;
    [SerializeField] private GameObject playerCam;
    [SerializeField] private Transform attackPos;
    [SerializeField] private fireBallProjectile fireBallProj;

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

    void OnEnable()
    {
        voiceCommand.fireBall += fire;
        canAttack = true;
    }
    void OnDestroy()
    {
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
        Invoke(nameof(resetAttack),attackCoolDown);
    }

    void resetAttack()
    {
        canAttack = true;
    }
}
