using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class Freeze : SpellAbstract
{
    [Header("Assignables")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private FreezeProjectile freezeProjectile;
    [SerializeField] private AudioClip sfx_Freeze;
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
        voiceCommand.freeze += Fire;
    } 
    protected override void Unsubscribe()
    {
        voiceCommand.freeze -= Fire;    
    } 

    protected override float Cast(float power)
    {
        FreezeProjectile ball = ObjectPoolingManger.SpawnObject(freezeProjectile, attackPoint.position,Quaternion.LookRotation(playerCam.transform.forward));

        float ballScale = Mathf.Lerp(minProjectileScale, maxProjectileScale, power);
        float ballSpeed = Mathf.Lerp(maxProjectileSpeed, minProjectileSpeed, power);
        float damage = Mathf.Lerp(minProjectileDamage, maxProjectileDamage, power);

        ball.lunch(ballSpeed, ballScale, damage);

        SoundFXManger.Instance.PlaySoundFXClip(sfx_Freeze, transform.position, 1, true);
        CameraShakerHandler.Shake(shakeFire);

        return attackCoolDown;
    }
}
