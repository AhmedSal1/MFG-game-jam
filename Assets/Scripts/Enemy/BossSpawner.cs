using System;
using System.Collections;
using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    [Header("Boss")]
    public GameObject bossPrefab;
    [Tooltip("Point where the boss spawn")]
    public Transform bossSpawnPoint;
    [Min(0f)] public float spawnDelay = 2f;

    [Header("Activation")]
    [Min(0f)] public float activationRadius = 4f;

    public event Action<BossSpawner, GameObject> onBossSpawned;

    Transform player;
    bool activated;

    void OnEnable()
    {
        activated = false;
    }

    public void Init(Transform target)
    {
        player = target;
    }

    void Update()
    {
        if (activated || player == null) return;

        if ((player.position - transform.position).sqrMagnitude <= activationRadius * activationRadius)
            Activate();
    }

    public void Activate()
    {
        if (activated) return;

        if (bossPrefab == null)
        {
            Debug.LogWarning("BossSpawner: bossPrefab is not assigned", this);
            return;
        }

        activated = true;
        StartCoroutine(SpawnBoss());
    }

    IEnumerator SpawnBoss()
    {
        yield return new WaitForSeconds(spawnDelay);

        Vector3 pos = bossSpawnPoint != null ? bossSpawnPoint.position : transform.position;

        Quaternion rot = Quaternion.identity;
        if (player != null)
        {
            Vector3 dir = player.position - pos;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f) rot = Quaternion.LookRotation(dir);
        }

        GameObject boss = ObjectPoolingManger.SpawnObject(bossPrefab, pos, rot);
        onBossSpawned?.Invoke(this, boss);
        MusicFader.instance.changeMusic(MusicFader.instance.bossMusic);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, activationRadius);
    }
}