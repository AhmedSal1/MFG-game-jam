using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class ShockWaveSpawn : MonoBehaviour
{
    [SerializeField] private AudioClip sfx_ShockWave;
    [SerializeField] private ParticleSystem shockWaveEff;
    [SerializeField] private ShakeData shakeWave;
    public void cast(int stacks)
    {
        float damage = 5 * Mathf.Pow(1.1f, stacks);
        float scale = 6 * Mathf.Pow(1.1f, stacks);
        float knockBack = 25 * Mathf.Pow(1.1f, stacks);
        RaycastHit[] hits = Physics.SphereCastAll(transform.position,scale,transform.forward,0);
        foreach (var hit in hits)
        {
            if(hit.collider.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.TakeDamage((int)damage);
                Vector3 dir = enemy.gameObject.transform.position - transform.position;
                dir.y = 0.5f;
                enemy.KnockBack(knockBack,dir);
            }
        }

        SoundFXManger.Instance.PlaySoundFXClip(sfx_ShockWave, transform.position, 1, true);
        ParticalManger.instance.PlayPartical(shockWaveEff, transform,scale);
        CameraShakerHandler.Shake(shakeWave);
    }
}
