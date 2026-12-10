using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class ShockWave : SpellAbstract
{


    //feel
    [SerializeField] private AudioClip sfx_ShockWave;
    [SerializeField] private ParticleSystem shockWaveEff;
    [SerializeField] private ShakeData shakeWave;

    [Header("Configration")]
    [SerializeField] private float attackCoolDown = 2.5f;
    [SerializeField] private float maxProjectileKnockBackForce = 20f;
    [SerializeField] private float minProjectileKnockBackForce = 4f;
    [SerializeField] private float minProjectileScale = 10f;
    [SerializeField] private float maxProjectileScale = 25f;
    [SerializeField] private float minProjectileDamage = 7f;
    [SerializeField] private float maxProjectileDamage = 15f;

    protected override void Subscribe()  
    {
        voiceCommand.shockWave += Fire;
    } 
    protected override void Unsubscribe()
    {
    voiceCommand.shockWave -= Fire;    
    } 

    protected override float Cast(float power)
    {

        float KnockBackForce = Mathf.Lerp(minProjectileKnockBackForce, maxProjectileKnockBackForce, power);
        float ballScale = Mathf.Lerp(minProjectileScale, maxProjectileScale, power);
        float damage = Mathf.Lerp(minProjectileDamage, maxProjectileDamage, power);

        RaycastHit[] hits = Physics.SphereCastAll(transform.position,ballScale,transform.forward,0);
        foreach (var hit in hits)
        {
            if(hit.collider.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.TakeDamage((int)damage);
                Vector3 dir = enemy.gameObject.transform.position - transform.position;
                dir.y = 0.5f;
                enemy.KnockBack(KnockBackForce,dir);
            }
        }

        SoundFXManger.Instance.PlaySoundFXClip(sfx_ShockWave, transform.position, 1, true);
        ParticalManger.instance.PlayPartical(shockWaveEff, transform,ballScale);
        CameraShakerHandler.Shake(shakeWave);

        return attackCoolDown;
    }
}
