using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AI;

public class Shrine : MonoBehaviour, IInteractable
{
    [Header("References")]
    public EnemySpawner spawner;

    [Header("Spawn")]
    public int EnemyCount = 10;
    public float statMultiplier = 2f;
    public float innerRadius = 2f;
    public float outerRadius = 4f;
    public float minDistanceBetweenEnemies = 2.5f;
    public int maxAttemptsForEnemy = 30;

    [Header("Completion")]
    public float destroyDelay = 0f;

    public event System.Action<Shrine> onCompleted;

    readonly List<Enemy> spawnedEnemies = new List<Enemy>();
    bool activated;

    private void OnEnable()
    {
        activated = false;
        spawnedEnemies.Clear();

        if (spawner == null)
        {
            spawner = FindFirstObjectByType<EnemySpawner>();
        }
    }

    public void Interact()
    {
        if (activated) return;

        Activate();
    }

    public void Activate()
    {
        if (activated) return;

        MusicFader.instance.changeMusic(MusicFader.instance.intenceMusic);

        if (spawner == null || spawner.enemyTypes.Count == 0)
        {
            Debug.LogWarning("Shrine: enemySpawner don't exist or no enemy in the list");
            return;
        }

        activated = true;

        float difficulty = spawner.difficulty;

        List<Vector3> usedPositions = new List<Vector3>();

        for (int i = 0; i < EnemyCount; i++)
        {
            var type = spawner.enemyTypes[Random.Range(0, spawner.enemyTypes.Count)];
            if (type.prefab == null) continue;

            Vector3 pos = GetSpawnPosition(usedPositions);
            usedPositions.Add(pos);

            GameObject enemy = ObjectPoolingManger.SpawnObject(type.prefab, pos, Quaternion.identity);

            foreach (var scalable in enemy.GetComponents<IDifficultyScalable>())
                scalable.ApplyDifficulty(difficulty, statMultiplier);

            if (enemy.TryGetComponent(out Enemy e))
            {
                spawnedEnemies.Add(e);
                e.onDeath += OnEnemyDied;
            }
        }

        if (spawnedEnemies.Count == 0)
            activated = false;
    }

    void OnEnemyDied(Enemy enemy)
    {
        enemy.onDeath -= OnEnemyDied;
        spawnedEnemies.Remove(enemy);

        if (spawnedEnemies.Count == 0)
            CompleteChallenge();
    }

    void CompleteChallenge()
    {
        if (DataManager.Instance != null)
            DataManager.Instance.AddKey();

        RefrenceManger.Instance.chest.gameObject.SetActive(true);
        RefrenceManger.Instance.chest.text = "SHRINE BEATEN";
        RefrenceManger.Instance.chest.alpha = 0;
        RefrenceManger.Instance.chest.DOFade(1,1f).OnComplete(()=> { RefrenceManger.Instance.chest.DOFade(0,3).OnComplete(()=>{RefrenceManger.Instance.chest.gameObject.SetActive(false);}).SetUpdate(true);});
        MusicFader.instance.changeMusic(MusicFader.instance.gameMusic);
        onCompleted?.Invoke(this);
        Destroy(gameObject, destroyDelay);
    }

    Vector3 GetSpawnPosition(List<Vector3> used)
    {
        Vector3 best = transform.position;
        float bestMinDist = -1f;

        for (int attempt = 0; attempt < maxAttemptsForEnemy; attempt++)
        {
            float angle = Random.value * Mathf.PI * 2f;
            float r = Mathf.Sqrt(Random.Range(innerRadius * innerRadius, outerRadius * outerRadius));
            Vector3 candidate = transform.position + new Vector3(Mathf.Cos(angle) * r, 0f, Mathf.Sin(angle) * r);

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                continue;

            Vector3 flat = hit.position - transform.position;
            flat.y = 0f;
            float dist = flat.magnitude;
            if (dist < innerRadius || dist > outerRadius) continue;

            float minDist = float.MaxValue;
            foreach (var u in used)
                minDist = Mathf.Min(minDist, Vector3.Distance(u, hit.position));

            if (minDist >= minDistanceBetweenEnemies)
                return hit.position;

            if (minDist > bestMinDist)
            {
                bestMinDist = minDist;
                best = hit.position;
            }
        }

        return best;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        DrawCircle(transform.position, innerRadius);
        Gizmos.color = Color.red;
        DrawCircle(transform.position, outerRadius);
    }

    static void DrawCircle(Vector3 center, float radius, int segments = 64)
    {
        Vector3 prev = center + new Vector3(radius, 0f, 0f);
        for (int i = 1; i <= segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            Vector3 next = center + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}