using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class Lightning : SpellAbstract
{
    //feel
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

    protected override void Subscribe()
    {
        voiceCommand.thunder += Fire;
    }
    protected override void Unsubscribe() 
    {
        voiceCommand.thunder -= Fire;
    }

    protected override float Cast(float power)
    {
        float range = Mathf.Lerp(minLightningRange, maxLightningRange, power);
        float cooldown = Mathf.Lerp(maxAttackCoolDown, minAttackCoolDown, power);
        float size = Mathf.Lerp(1, 10, power);
        float damage = Mathf.Lerp(minLightningDamage, maxLightningamage, power);

        var main = lightningParticle.main;

        if (Physics.SphereCast(playerCam.transform.position, 1, playerCam.transform.forward,out RaycastHit hit, range, ~RefrenceManger.Instance.playerLayer))
        {
            if (hit.collider.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.TakeDamage((int)damage);
            }

            ParticalManger.instance.PlayPartical(lightningHitParticle, hit.point);
            main.startSpeed = hit.distance;
        }
        else
        {
            main.startSpeed = range;
        }

        SoundFXManger.Instance.PlaySoundFXClip(sfx_Lightning, transform.position, 1, true);

        main.startSize = size;
        lightningParticle.Play();
        CameraShakerHandler.Shake(shake);

        return cooldown;
    }
}