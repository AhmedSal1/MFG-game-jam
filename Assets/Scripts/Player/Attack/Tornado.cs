using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class Tornado : SpellAbstract
{
    [SerializeField] private Transform attackPos;
    [SerializeField] private TornadoProjectile tornado;

    //feel
    [SerializeField] private AudioClip sfx_Tornado;
    [SerializeField] private ShakeData shakeFire;

    [Header("Configration")]
    [SerializeField] private float attackCoolDown = 1;
    [SerializeField] private float maxProjectileSpeed = 3f;
    [SerializeField] private float minProjectileSpeed = 0.4f;
    [SerializeField] private float minProjectileScale = 1f;
    [SerializeField] private float maxProjectileScale = 6f;
    [SerializeField] private float minProjectileDamage = 7f;
    [SerializeField] private float maxProjectileDamage = 25f;
    [SerializeField] private float minProjectileDuration = 2f;
    [SerializeField] private float maxProjectileDuration = 7f;    
    [SerializeField] private float minProjectileKnockBack = 2f;
    [SerializeField] private float maxProjectileKnockBack  = 7f;

    protected override void Subscribe()  
    {
        voiceCommand.tornado += Fire;
    } 
    protected override void Unsubscribe()
    {
        voiceCommand.tornado -= Fire;    
    } 

    protected override float Cast(float power)
    {
        TornadoProjectile tor = ObjectPoolingManger.SpawnObject(tornado, attackPos.position,Quaternion.LookRotation(playerCam.transform.forward));

        float ballScale = Mathf.Lerp(minProjectileScale, maxProjectileScale, power);
        float ballSpeed = Mathf.Lerp(maxProjectileSpeed, minProjectileSpeed, power);
        float damage = Mathf.Lerp(minProjectileDamage, maxProjectileDamage, power);
        float duration = Mathf.Lerp(minProjectileDuration, maxProjectileDuration, power);
        float knockBack = Mathf.Lerp(minProjectileKnockBack, maxProjectileKnockBack, power);

        tor.lunch(duration,ballSpeed,ballScale,damage,knockBack);

        SoundFXManger.Instance.PlaySoundFXClip(sfx_Tornado, transform.position, 1, true);
        CameraShakerHandler.Shake(shakeFire);

        return attackCoolDown;
    }
}
