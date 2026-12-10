using System.Collections;
using System.Collections.Generic;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class BeeMissile : SpellAbstract
{
    [SerializeField] private Transform attackPos;
    [SerializeField] private BeeProjectile beeProjectile;

    //feel
    [SerializeField] private AudioClip sfx_BeeLunch;

    [Header("Configration")]
    [SerializeField] private float attackCoolDown = 1;
    [SerializeField] private float maxProjectileSpeed = 20f;
    [SerializeField] private float minProjectileSpeed = 4f;
    [SerializeField] private float minProjectileScale = 0.5f;
    
    [SerializeField] private int maxProjectileAmount = 6;
    [SerializeField] private int minProjectileAmount = 1;
    [SerializeField] private float maxProjectileScale = 3f;
    [SerializeField] private float minProjectileDamage = 10f;
    [SerializeField] private float maxProjectileDamage = 25f;

    protected override void Subscribe()  
    {
        voiceCommand.bee += Fire;
    } 
    protected override void Unsubscribe()
    {
        voiceCommand.bee -= Fire;    
    } 

    protected override float Cast(float power)
    {
        int amount = Mathf.RoundToInt(Mathf.Lerp(minProjectileAmount, maxProjectileAmount, power));
        float ballScale = Mathf.Lerp(minProjectileScale, maxProjectileScale, power);
        float ballSpeed = Mathf.Lerp(minProjectileSpeed, maxProjectileSpeed, power);
        float damage = Mathf.Lerp(minProjectileDamage, maxProjectileDamage, power);
        
        StartCoroutine(SpawnBee(amount,ballScale, ballSpeed,damage));

        SoundFXManger.Instance.PlaySoundFXClip(sfx_BeeLunch, transform.position, 1, true);

        return attackCoolDown;
    }
    IEnumerator SpawnBee(int amount, float ballScale,float ballSpeed,float damage)
    {
        for(int i = 0; i < amount; i++)
        {
            BeeProjectile ball = ObjectPoolingManger.SpawnObject(beeProjectile, attackPos.position,Quaternion.LookRotation(playerCam.transform.forward));

            ball.lunch(randomEnemyTarget(ballScale * 14), ballSpeed, damage, ballScale);

            yield return new WaitForSeconds(0.1f);
        }
    }
    GameObject randomEnemyTarget(float range)
    {
        Collider[] hits = Physics.OverlapSphere(attackPos.position, range);
        List<Enemy> validEnemies = new List<Enemy>();

        foreach (var hit in hits)
        {
            var enemy = hit.GetComponentInParent<Enemy>();
            if (enemy != null && !validEnemies.Contains(enemy))
            {
                validEnemies.Add(enemy);
            }
        }

        if (validEnemies.Count == 0)
        {
            return null;
        }

        int randomIndex = Random.Range(0, validEnemies.Count);
        return validEnemies[randomIndex].gameObject;
    }
}
