using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public interface IDifficultyScalable
{
    void ApplyDifficulty(float difficulty, float multiplier);
}

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemyType
    {
        public GameObject prefab;
        [Min(0f)] public float weight = 1f;
        public float minDifficulty = 0f;
    }

    public List<EnemyType> enemyTypes = new List<EnemyType>();

    public float difficulty = 1f;
    public float spawnRadius = 30f;
    public float baseSpawnInterval = 1f;
    public int baseEnemiesPerSpawn = 2;
    public int baseMaxAlive = 35;
    public float difficultyIncrease = 1f;

    [SerializeField] float difficultyTimer = 120f;

    float difficultyIncreaseTime;
    float timer;
    int aliveCount;

    float SpawnInterval => baseSpawnInterval / difficulty;
    int EnemiesPerSpawn => Mathf.Max(1, Mathf.RoundToInt(baseEnemiesPerSpawn * (difficulty * 0.5f)));
    int MaxAlive => Mathf.RoundToInt(baseMaxAlive * difficulty);

    private void Start()
    {
        difficultyIncreaseTime = difficultyTimer;

        DataManager.Instance.difficulty = (int)difficulty;
    }

    void Update()
    {
        difficultyTimer -= Time.deltaTime;

        if(difficultyTimer <= 0f)
        {
            difficultyTimer = difficultyIncreaseTime;
            difficulty += difficultyIncrease;
            DataManager.Instance.difficulty = (int)difficulty;
        }

        timer += Time.deltaTime;

        while (timer >= SpawnInterval)
        {
            timer -= SpawnInterval;
            SpawnWave();
        }
    }

    void SpawnWave()
    {
        for (int i = 0; i < EnemiesPerSpawn; i++)
        {
            if (aliveCount >= MaxAlive) return;
            SpawnOne();
        }
    }

    void SpawnOne()
    {
        GameObject prefab = PickEnemy();
        if (prefab == null) return;

        Vector3 pos = GetRandomNavMeshPosition(RefrenceManger.Instance.player.transform,spawnRadius);

        GameObject enemy = ObjectPoolingManger.SpawnObject(prefab, pos, Quaternion.identity);
        aliveCount++;

        foreach(var scalable in enemy.GetComponents<IDifficultyScalable>())
            scalable.ApplyDifficulty(difficulty, 1f);

        if (!enemy.TryGetComponent(out SpawnedEnemy tracker))
            tracker = enemy.AddComponent<SpawnedEnemy>();
        tracker.spawner = this;
    }

    GameObject PickEnemy()
    {
        float total = 0f;
        foreach (var e in enemyTypes)
            if (difficulty >= e.minDifficulty) total += e.weight;
        if (total <= 0f) return null;

        float roll = Random.value * total;
        foreach (var e in enemyTypes)
        {
            if (difficulty < e.minDifficulty) continue;
            roll -= e.weight;
            if (roll <= 0f) return e.prefab;
        }
        return null;
    }

    const int MaxSpawnAttempts = 10;

    Vector3 GetRandomNavMeshPosition(Transform origin, float radius)
    {
        Vector3 randomPoint = Random.insideUnitSphere * radius;
        randomPoint += origin.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, radius, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return origin.position;
    }

    public void OnEnemyDestroyed() => aliveCount = Mathf.Max(0, aliveCount - 1);
    public void SetDifficulty(float value) => difficulty = Mathf.Max(0.1f, value);
}

public class SpawnedEnemy : MonoBehaviour
{
    [HideInInspector] public EnemySpawner spawner;

    void OnDisable()
    {
        if (spawner != null) spawner.OnEnemyDestroyed();
    }
}