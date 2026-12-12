using UnityEngine;

public class Aegis : SpellAbstract
{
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
    [SerializeField] private float minDashForce = 2f;
    [SerializeField] private float maxDashForce  = 7f;    
    [SerializeField] private float minReduction = 0.3f;
    [SerializeField] private float maxReduction  = 1.3f;
    [SerializeField] private float dashDuration = 0.5f;

    void Start()
    {
        playerHealth = LevelingManger.instance.gameObject.GetComponent<PlayerHealth>();
    }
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
        Debug.Log(power);
        // float damage = Mathf.Lerp(minProjectileDamage, maxProjectileDamage, power);
        float duration = Mathf.Lerp(minProjectileDuration, maxProjectileDuration, power);
        float reduction = Mathf.Lerp(minReduction, maxReduction, power);
        float force = Mathf.Lerp(minDashForce, maxDashForce, power);
        // float knockBack = Mathf.Lerp(minProjectileKnockBack, maxProjectileKnockBack, power);
        playerHealth.gameObject.GetComponent<PlayerMovement>().dash(force,dashDuration);
        // tor.lunch(duration,ballSpeed,ballScale,damage,knockBack);
        playerHealth.damageReduction(reduction,duration);
        ParticalManger.instance.PlayPartical(aiges,attackPos,duration,1);
        SoundFXManger.Instance.PlaySoundFXClip(sfx_Aegis, transform.position, 1, true);
        // CameraShakerHandler.Shake(shakeFire);

        return attackCoolDown;
    }
}
