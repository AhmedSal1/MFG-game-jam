using UnityEngine;

public class Aegis : SpellAbstract
{
    [SerializeField] private Transform attackPos;

    //feel
    [SerializeField] private AudioClip sfx_Aegis;
    [SerializeField] private ParticleSystem aiges;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Configration")]
    [SerializeField] private float attackCoolDown = 1;
    [SerializeField] private float minProjectileDuration = 2f;
    [SerializeField] private float maxProjectileDuration = 7f;    
    [SerializeField] private float minProjectileKnockBack = 2f;
    [SerializeField] private float maxProjectileKnockBack  = 7f;    
    [SerializeField] private float minReduction = 0.3f;
    [SerializeField] private float maxReduction  = 1.3f;

    protected override void Subscribe()  
    {
        voiceCommand.Aegis += Fire;
    } 
    protected override void Unsubscribe()
    {
        voiceCommand.Aegis -= Fire;    
    } 

    protected override float Cast(float power)
    {
        // TornadoProjectile tor = ObjectPoolingManger.SpawnObject(tornado, attackPos.position,Quaternion.LookRotation(playerCam.transform.forward));

        // float ballScale = Mathf.Lerp(minProjectileScale, maxProjectileScale, power);
        // float ballSpeed = Mathf.Lerp(maxProjectileSpeed, minProjectileSpeed, power);
        // float damage = Mathf.Lerp(minProjectileDamage, maxProjectileDamage, power);
        float duration = Mathf.Lerp(minProjectileDuration, maxProjectileDuration, power);
        float reduction = Mathf.Lerp(minReduction, maxReduction, power);
        // float knockBack = Mathf.Lerp(minProjectileKnockBack, maxProjectileKnockBack, power);

        // tor.lunch(duration,ballSpeed,ballScale,damage,knockBack);
        playerHealth.damageReduction(reduction,duration);
        ParticalManger.instance.PlayPartical(aiges,attackPos,duration,1);
        SoundFXManger.Instance.PlaySoundFXClip(sfx_Aegis, transform.position, 1, true);
        // CameraShakerHandler.Shake(shakeFire);

        return attackCoolDown;
    }
}
