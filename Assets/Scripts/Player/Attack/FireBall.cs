using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class FireBall : SpellAbstract
{
    [Header("Assignables")]
    [SerializeField] private Transform attackPos;
    [SerializeField] private fireBallProjectile fireBallProj;

    //feel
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

    protected override void Subscribe()  
    {
        voiceCommand.fireBall += Fire;
    } 
    protected override void Unsubscribe()
    {
    voiceCommand.fireBall -= Fire;    
    } 

    protected override float Cast(float power)
    {
        fireBallProjectile ball = ObjectPoolingManger.SpawnObject(fireBallProj, attackPos.position,Quaternion.LookRotation(playerCam.transform.forward));

        float ballScale = Mathf.Lerp(minProjectileScale, maxProjectileScale, power);
        float ballSpeed = Mathf.Lerp(maxProjectileSpeed, minProjectileSpeed, power);
        float damage = Mathf.Lerp(minProjectileDamage, maxProjectileDamage, power);

        ball.lunch(ballSpeed, ballScale, damage);

        SoundFXManger.Instance.PlaySoundFXClip(sfx_FireBall, transform.position, 1, true);
        ParticalManger.instance.PlayPartical(fireParticle, attackPos);
        CameraShakerHandler.Shake(shakeFire);

        return attackCoolDown;
    }
}