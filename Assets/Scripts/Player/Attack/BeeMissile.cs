using System.Collections;
using System.Collections.Generic;
using FirstGearGames.SmoothCameraShaker;
using UnityEngine;

public class BeeMissile : SpellAbstract
{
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
    IEnumerator SpawnBee(int amount, float ballScale, float ballSpeed, float damage)
    {
        List<GameObject> enemies = GetEnemies(ballScale * 14);
        List<GameObject> pickedShit = new List<GameObject>(enemies);

        for(int i = 0; i < amount; i++)
        {
            BeeProjectile ball = ObjectPoolingManger.SpawnObject(beeProjectile, attackPos.position, Quaternion.LookRotation(playerCam.transform.forward));

            if(pickedShit.Count == 0) pickedShit.AddRange(enemies);

            GameObject target = null;
            if(pickedShit.Count > 0)
            {
                int rand = Random.Range(0, pickedShit.Count);
                target = pickedShit[rand];
                pickedShit.RemoveAt(rand);
            }

            ball.lunch(target, ballSpeed, damage, ballScale);

            yield return new WaitForSeconds(0.1f);
        }
    }

    List<GameObject> GetEnemies(float range)
    {
        List<GameObject> enemies = new List<GameObject>();

        foreach(var hit in Physics.OverlapSphere(attackPos.position, range))
        {
            var enemy = hit.GetComponentInParent<Enemy>();
            if(enemy != null && !enemies.Contains(enemy.gameObject))
                enemies.Add(enemy.gameObject);
        }

        return enemies;
    }
}
/*⠀⠀⠀⠀⠀⠀⠀⢀⣠⡴⠞⠛⠛⠛⠓⠶⣤⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⢀⣴⠟⠁⠀⠀⠀⣀⡤⠤⣄⣀⠙⠷⣄⢀⣀⣤⠴⠶⢤⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⢀⡾⠁⠀⠀⠀⣠⢋⣤⡀⠀⠀⠈⠳⣤⡾⠛⡁⠀⠀⠀⠀⠈⢷⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⢀⡿⠁⠀⠀⠀⠀⡇⠀⠹⣿⣄⣀⣤⡞⠁⣠⠞⠀⠀⠀⠀⠀⠀⠈⣷⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⡴⠶⠶⣄⣀⣠⣄⡀⠀⠀⠀⠀
⠀⠀⠀⣼⠁⠀⠀⠀⠀⠀⣇⠀⠀⠘⢿⡿⠋⠀⣴⠋⠀⠀⠀⠀⠀⠀⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⡾⠋⠀⠀⣠⠟⠋⠀⠈⣷⠀⠀⠀⠀
⠀⠀⢠⡏⠀⠀⠀⠀⠀⠀⠈⠦⣀⣠⡟⠁⢀⡼⠁⣀⣤⣾⣿⣷⡄⠀⠀⢀⡿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣤⣀⠀⠀⣰⠟⠀⠀⢀⡞⠁⠀⠀⣤⠞⠛⢷⡀⠀⠀
⠀⠀⢸⡇⠀⠀⠀⠀⠀⠀⠀⠀⢨⡟⠀⣀⣾⡷⠛⠉⠀⠿⠁⠀⠹⣦⠀⣼⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⣾⠁⠀⠉⠳⣤⠏⠀⠀⢠⠎⠀⠀⢠⠞⠁⠀⠀⣸⠇⠀⠀
⠀⠀⢸⠃⠀⠀⠀⠀⠀⠀⠀⢠⡟⣴⣿⡿⠿⠿⠦⠀⠀⠀⡜⠉⢑⣌⢿⡇⠀⠀⣀⡀⠀⠀⠀⠀⠀⠀⢻⡄⠀⠀⠀⠏⠀⠀⠀⠀⠀⠀⠠⠋⠀⠀⠀⣰⠏⠀⠀⠀
⠀⠀⢸⡄⠀⠀⠀⠀⠀⠀⠀⡾⠁⣿⡏⠀⣠⠔⠂⢤⡀⠀⢣⠀⡁⡟⣆⡿⠞⠛⠉⠙⠛⢦⡀⠀⠀⠀⠀⠹⣆⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣼⣫⣤⣤⣤⡀
⠀⠀⢸⡇⠀⠀⠀⠀⠀⠀⣸⠇⢀⣽⡇⠀⡇⠀⢰⢁⣾⣆⠈⢢⡐⣽⠏⠀⠀⠀⠀⠀⠀⠀⢻⡄⠀⠀⠀⠀⢻⡀⠀⠠⣶⠀⣤⡀⠀⠀⠀⠀⠀⠈⠉⠀⠀⠀⠀⣿
⠀⠀⢈⣇⠀⠀⠀⠀⠀⠀⣿⠴⠛⠁⠀⠀⢳⠀⠸⠈⣧⣼⡆⠀⠸⠏⠀⠀⠀⠀⠀⠀⠀⠀⢘⡇⠀⠀⠀⠀⢸⡇⠀⠀⠁⠀⠋⢠⣶⠀⠀⠀⠀⠀⠀⠀⣀⣤⠾⠃
⠀⢠⡟⠹⠀⠀⠀⠀⠀⢰⣏⠀⠀⠀⠀⠀⠀⠱⢄⠑⠌⢻⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣸⠇⠀⠀⠀⢠⡞⢳⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡾⠛⠋⠉⠀⠀⠀
⠀⣿⠀⠀⠀⠀⠀⠀⠀⢸⡟⠷⣤⣀⠀⠀⠀⠀⠀⠉⠁⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣴⣿⠀⠀⠀⠀⢸⣇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⠟⠁⠀⠀⠀⠀⠀⠀
⠀⢻⡄⠀⠀⠀⠀⠀⠀⢸⡇⠀⠈⠉⠉⠉⠙⢳⡄⠀⢠⣤⣤⣄⣀⣾⣶⣶⣤⣤⣶⣾⣿⣿⡿⠀⠀⠀⠀⣰⠟⢦⣀⠀⠀⠀⠀⠀⠲⠶⣿⠁⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠻⣄⡀⠀⢀⣴⠞⠛⠛⠛⠶⣤⣀⠀⠀⣼⠇⠀⠸⣿⣿⣿⣿⣿⣿⣿⣿⡟⠿⠿⢿⡟⠁⠀⠀⢀⣼⠋⠀⠀⠙⠳⢦⣤⣀⣀⣀⣴⠏⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠈⠙⠲⣾⠁⠀⣠⠤⣤⣄⠈⠉⠛⠛⠁⠀⠀⠀⠹⣿⣿⣿⣿⣿⡿⠯⠤⣶⠂⢸⡇⠀⠀⣠⡾⠁⠀⠀⠀⠀⠀⠀⠀⣽⠋⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⢹⡄⠀⠀⠔⠋⠙⢧⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⣿⠿⠁⠤⠶⢶⣿⠀⢸⡇⢀⡼⠋⠀⠀⠀⠀⠀⠀⠀⢀⣼⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠻⣦⡀⠀⠀⠀⠀⠀⣠⣾⠳⣤⡀⠀⠀⠀⠀⠈⢦⡀⠀⠀⢈⡟⠀⢸⡷⠋⠀⠀⠀⠀⠀⠀⠀⠀⢀⡾⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠈⠙⠳⠶⠶⠶⠞⠋⠹⣆⠈⠛⢦⣄⠀⠀⠀⠀⠙⠲⠖⠊⢀⡴⢻⡇⠀⠀⠀⠀⠀⠀⠀⠀⣠⠟⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⠀⠀⠀⠙⢷⣄⠀⠀⠀⣀⣠⣴⡟⠁⠸⣇⠀⠀⠀⠀⠀⠀⣠⡾⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣀⡀⠀⠀⣿⠀⠀⣴⣦⡴⠛⣷⡴⠛⠉⠁⡾⠀⠀⠀⢻⡀⠀⠀⠀⠀⠴⠻⣦⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⣀⣠⣤⣤⣤⣄⣀⡀⠀⢠⡟⠉⠉⢿⡀⠀⠙⠷⠞⠃⠀⣀⣼⡏⠀⠀⠀⢸⡇⠀⠀⠀⠈⢷⡀⠀⠀⠀⠀⠀⠈⢻⣦⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⣾⠉⠀⠀⠀⠀⠀⠉⠉⠛⠻⠄⠀⠀⠸⣧⠀⠀⠀⣀⡴⠟⢿⡀⠙⢷⡄⠀⣾⠁⠀⠀⠀⠀⠀⠙⢦⣄⠀⠀⠀⠀⢸⡏⢷⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠙⢶⣤⣀⣀⡤⠄⠀⠀⠀⣀⠀⠀⣠⣤⣼⣧⣤⠞⠋⠀⠀⠈⢷⡀⠀⠻⣦⣿⠀⠀⠀⠀⠀⠀⠀⠀⠉⠛⠶⣤⣄⣸⠃⠀⠻⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⢩⣟⡀⠀⠀⠀⣤⣙⠃⠀⠁⣤⡴⠋⠁⠀⠀⠀⠀⠀⠈⢳⡄⠀⠀⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠉⠀⠀⠀⠹⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⡼⠋⠀⠀⠀⢀⣬⡅⠀⠀⢸⡏⠀⠀⠀⠀⠀⠀⠀⠀⣀⣤⠿⣦⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢻⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⢸⣧⠖⠂⠀⠀⠀⠁⠀⠀⠀⠸⣇⠀⠀⠀⠀⠀⣠⡴⠛⠉⠀⠀⣼⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⣇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⣰⠟⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⠷⣤⣀⣴⠟⢹⠇⠀⠀⢀⡾⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⢠⡏⠀⠀⢀⣠⢧⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣤⠶⠟⠛⠛⠒⣾⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠛⠶⠞⠋⠁⠀⠙⠳⢦⣤⣀⣀⣸⡶⠦⣴⠋⠀⠀⠀⠀⠀⢀⡏⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠉⠀⠀⢰⡏⠀⠀⠀⠀⠀⠀⠀⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⡼⣧⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣸⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡾⠋⠀⢻⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⡟⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣸⠃⠀⠀⠀⢳⡄⠀⠀⠘⠳⢦⣄⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣾⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢹⡄⠀⠀⠀⢹⡝⠄⠀⠀⠀⠀⠈⠉⠛⠶⢤⣄⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⢷⡀⠀⠀⠈⢷⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⢈⣽⣿⠛⠶⢶⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⡏⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢿⡈⢷⣄⠀⠀⠀⠙⠳⢦⣄⣀⣀⣀⣀⣠⡴⠟⠁⢹⡆⠀⣾⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⢳⣄⠙⢷⣄⡀⠀⠀⠀⠀⠉⠉⠉⠉⠀⠀⠀⢀⣾⠀⢠⡟⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣾⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠳⣦⣈⠙⠳⢦⣤⣀⣀⡀⠀⠀⣀⣀⣴⢾⡇⠀⣼⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡟⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠙⠛⠶⠶⣮⡉⠉⠉⠉⠉⣁⣠⠟⠀⢠⡟⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠙⠛⠛⠛⠛⠉⠁⠀⠀⣸⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣾⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⠴⠟⠒⠂⠀⠀⠀⠀⠀⠀⠀⠀⢠⡏⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡾⢁⣀⣀⣀⣀⣀⠀⠀⠀⠀⠀⠀⠀⣸⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣸⠟⠋⠉⠁⠀⠈⠉⠛⠶⣄⡀⠀⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣼⣷⠶⠖⠶⠶⣤⣀⠀⠀⠀⠈⠻⣦⠀⠀⠸⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣰⣿⠾⠛⠛⠛⠶⣤⡉⢳⣄⠀⠀⠀⠈⢷⡄⢀⡇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⠁⠀⠀⠀⠀⠀⠈⠻⣆⠙⣧⡀⠀⠀⠀⢻⣾⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢻⡄⠀⠀⠀⠀⠀⠀⠀⠙⣧⠈⢷⡀⠀⠀⠀⠻⡆⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠻⣆⠀⠀⠀⠀⠀⣀⣀⡼⣦⠈⢷⡀⠀⠀⠀⢻⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⣷⠒⠚⠉⠉⠁⠀⠀⠈⢷⡈⢷⡀⠀⠀⠈⣧⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢹⡆⠀⠀⠀⠀⠀⠀⠀⠈⢷⡈⣷⠀⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⣧⠀⠀⠀⠀⠀⠀⠀⠀⠘⣇⢸⡇⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠹⣆⠀⠀⠀⠀⠀⠀⠀⠀⣿⠈⡇⢀⣼⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⢷⣄⠀⠀⠀⠀⠀⣸⠇⣸⠷⠛⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀
⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⠳⠶⢤⣶⣾⠿⠞⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀*/
