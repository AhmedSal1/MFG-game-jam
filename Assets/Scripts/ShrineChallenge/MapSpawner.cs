using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class MapSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;

    [Header("Placement (NavMesh)")]
    public int areaMask = NavMesh.AllAreas;
    public float minDistanceFromPlayer = 15f;
    public float minDistanceBetweenObjects = 8f;
    public int maxAttempts = 50;

    [Header("Ground Alignment")]
    public LayerMask groundMask = ~0;
    public bool alignToSlope = true;
    [Range(0f, 90f)] public float maxSlopeAngle = 35f;
    public float raycastHeight = 5f;

    [Header("Valid Zones")]
    public bool requireReachable = true;
    public Transform reachabilityOrigin;
    public List<BoxCollider> spawnZones = new List<BoxCollider>();
    public List<BoxCollider> excludedZones = new List<BoxCollider>();

    [Header("Shrine")]
    public GameObject shrinePrefab;
    public int maxShrines = 5;
    public float delayBetweenShrines = 3f;

    [Header("Boss")]
    public GameObject bossSpawnerPrefab;
    public float delayBeforeBossSpawner = 3f;

    [Header("Chest")]
    public GameObject chestPrefab;
    public int initialChests = 5;
    public int minChestsOnOpen = 2;
    public int maxChestsOnOpen = 3;
    public int maxActiveChests = 30;

    [Header("Chest Price")]
    [Min(0)] public int startingChestCost = 5;
    [Min(0)] public int chestCostGrowth = 3;

    int currentChestCost;

    Vector3[] vertices;
    int[] indices;
    int[] validTriangles;
    float[] cumulativeAreas;
    float totalArea;
    NavMeshPath path;

    int shrinesSpawned;
    int shrinesCompleted;
    BossSpawner currentBossSpawner;
    Shrine currentShrine;
    readonly List<ModifierChest> activeChests = new List<ModifierChest>();

    void Start()
    {
        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (reachabilityOrigin == null) reachabilityOrigin = player;
        path = new NavMeshPath();

        RebuildNavMeshCache();

        SpawnNextShrine();

        currentChestCost = startingChestCost;

        for (int i = 0; i < initialChests; i++)
            SpawnChest();
    }

    public void RebuildNavMeshCache()
    {
        NavMeshTriangulation tri = NavMesh.CalculateTriangulation();
        vertices = tri.vertices;
        indices = tri.indices;

        int triCount = indices.Length / 3;
        var valid = new List<int>(triCount);
        var cumulative = new List<float>(triCount);
        totalArea = 0f;

        for (int t = 0; t < triCount; t++)
        {
            if ((areaMask & (1 << tri.areas[t])) == 0) continue;

            Vector3 a = vertices[indices[t * 3]];
            Vector3 b = vertices[indices[t * 3 + 1]];
            Vector3 c = vertices[indices[t * 3 + 2]];

            float area = Vector3.Cross(b - a, c - a).magnitude * 0.5f;
            if (area <= 0.0001f) continue;

            Vector3 centroid = (a + b + c) / 3f;
            if (!IsInsideAllowedZones(centroid)) continue;

            totalArea += area;
            valid.Add(t);
            cumulative.Add(totalArea);
        }

        validTriangles = valid.ToArray();
        cumulativeAreas = cumulative.ToArray();

        if (validTriangles.Length == 0)
            Debug.LogWarning("MapSpawner: no valid NavMesh triangle found");
    }

    #region Shrine

    void SpawnNextShrine()
    {
        if (shrinePrefab == null || shrinesSpawned >= maxShrines) return;

        if (!TryGetSpawnPoint(out Vector3 pos, out Quaternion rot))
        {
            StartCoroutine(SpawnShrineAfter(1f));
            return;
        }

        GameObject go = ObjectPoolingManger.SpawnObject(shrinePrefab, pos, rot);
        shrinesSpawned++;

        if (go.TryGetComponent(out Shrine shrine))
        {
            currentShrine = shrine;
            shrine.onCompleted += OnShrineCompleted;
        }
    }

    void OnShrineCompleted(Shrine shrine)
    {
        shrine.onCompleted -= OnShrineCompleted;
        if (currentShrine == shrine) currentShrine = null;

        shrinesCompleted++;

        if (shrinesCompleted >= maxShrines)
            StartCoroutine(SpawnBossSpawner());
        else
            StartCoroutine(SpawnShrineAfter(delayBetweenShrines));
    }

    IEnumerator SpawnShrineAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        SpawnNextShrine();
    }

    #endregion

    #region Boss

    IEnumerator SpawnBossSpawner()
    {
        if (bossSpawnerPrefab == null)
        {
            Debug.LogWarning("MapSpawner: bossSpawnerPrefab not assigned");
            yield break;
        }

        yield return new WaitForSeconds(delayBeforeBossSpawner);

        Vector3 pos;
        Quaternion rot;

        while (!TryGetSpawnPoint(out pos, out rot))
            yield return new WaitForSeconds(1f);

        GameObject go = ObjectPoolingManger.SpawnObject(bossSpawnerPrefab, pos, rot);

        if (go.TryGetComponent(out BossSpawner bossSpawner))
        {
            currentBossSpawner = bossSpawner;
            bossSpawner.Init(player);
        }
        else
        {
            Debug.LogWarning("MapSpawner: The boss spawner prefab does not have the BossSpawner component.", go);
        }
    }

    #endregion

    #region Chest

    void SpawnChest()
    {
        if (chestPrefab == null) return;
        if (maxActiveChests > 0 && activeChests.Count >= maxActiveChests) return;
        if (!TryGetSpawnPoint(out Vector3 pos, out Quaternion rot)) return;

        GameObject go = ObjectPoolingManger.SpawnObject(chestPrefab, pos, rot);

        if (go.TryGetComponent(out ModifierChest chest))
        {
            chest.currentNeededMoney = currentChestCost;
            activeChests.Add(chest);
            chest.onOpened += OnChestOpened;
        }
    }

    void OnChestOpened(ModifierChest chest)
    {
        chest.onOpened -= OnChestOpened;
        activeChests.Remove(chest);

        currentChestCost += chestCostGrowth;
        foreach (var other in activeChests)
        {
            if (other != null) other.currentNeededMoney = currentChestCost;
        }

        int amount = Random.Range(minChestsOnOpen, maxChestsOnOpen + 1);
        for (int i = 0; i < amount; i++)
            SpawnChest();
    }

    #endregion

    #region Random point on NavMesh

    bool TryGetSpawnPoint(out Vector3 result, out Quaternion rotation)
    {
        result = Vector3.zero;
        rotation = Quaternion.identity;
        if (validTriangles == null || validTriangles.Length == 0) return false;

        float minPlayerSqr = minDistanceFromPlayer * minDistanceFromPlayer;
        float minObjSqr = minDistanceBetweenObjects * minDistanceBetweenObjects;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 candidate = RandomPointOnNavMesh();

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 1f, areaMask))
                continue;

            Vector3 p = hit.position;

            if (player != null && (p - player.position).sqrMagnitude < minPlayerSqr)
                continue;

            if (IsTooCloseToOthers(p, minObjSqr))
                continue;

            if (!IsInsideAllowedZones(p))
                continue;

            if (requireReachable && !IsReachable(p))
                continue;

            if (!TryGetGround(p, out Vector3 groundPoint, out Vector3 normal))
                continue;

            if (Vector3.Angle(normal, Vector3.up) > maxSlopeAngle)
                continue;

            result = groundPoint;
            rotation = GetRotation(normal);
            return true;
        }

        return false;
    }

    Vector3 RandomPointOnNavMesh()
    {
        float r = Random.value * totalArea;
        int idx = System.Array.BinarySearch(cumulativeAreas, r);
        if (idx < 0) idx = ~idx;
        idx = Mathf.Clamp(idx, 0, validTriangles.Length - 1);

        int t = validTriangles[idx];
        Vector3 a = vertices[indices[t * 3]];
        Vector3 b = vertices[indices[t * 3 + 1]];
        Vector3 c = vertices[indices[t * 3 + 2]];

        float r1 = Mathf.Sqrt(Random.value);
        float r2 = Random.value;
        return (1f - r1) * a + r1 * (1f - r2) * b + r1 * r2 * c;
    }

    bool IsTooCloseToOthers(Vector3 p, float minSqr)
    {
        if (currentShrine != null && (currentShrine.transform.position - p).sqrMagnitude < minSqr)
            return true;

        if (currentBossSpawner != null && (currentBossSpawner.transform.position - p).sqrMagnitude < minSqr)
            return true;

        foreach (var chest in activeChests)
        {
            if (chest != null && (chest.transform.position - p).sqrMagnitude < minSqr)
                return true;
        }

        return false;
    }

    bool IsReachable(Vector3 target)
    {
        if (reachabilityOrigin == null) return true;

        if (!NavMesh.SamplePosition(reachabilityOrigin.position, out NavMeshHit originHit, 2f, areaMask))
            return true;

        return NavMesh.CalculatePath(originHit.position, target, areaMask, path)
               && path.status == NavMeshPathStatus.PathComplete;
    }

    bool IsInsideAllowedZones(Vector3 p)
    {
        foreach (var zone in excludedZones)
            if (zone != null && IsInsideBox(zone, p)) return false;

        if (spawnZones.Count == 0) return true;

        foreach (var zone in spawnZones)
            if (zone != null && IsInsideBox(zone, p)) return true;

        return false;
    }

    static bool IsInsideBox(BoxCollider box, Vector3 worldPoint)
    {
        Vector3 local = box.transform.InverseTransformPoint(worldPoint) - box.center;
        Vector3 half = box.size * 0.5f;
        return Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.y) <= half.y && Mathf.Abs(local.z) <= half.z;
    }

    void OnDrawGizmosSelected()
    {
        DrawZones(spawnZones, new Color(0f, 1f, 0f, 0.15f), Color.green);
        DrawZones(excludedZones, new Color(1f, 0f, 0f, 0.15f), Color.red);
    }

    static void DrawZones(List<BoxCollider> zones, Color fill, Color wire)
    {
        if (zones == null) return;
        foreach (var box in zones)
        {
            if (box == null) continue;
            Gizmos.matrix = box.transform.localToWorldMatrix;
            Gizmos.color = fill;
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = wire;
            Gizmos.DrawWireCube(box.center, box.size);
        }
        Gizmos.matrix = Matrix4x4.identity;
    }

    bool TryGetGround(Vector3 p, out Vector3 point, out Vector3 normal)
    {
        Vector3 origin = p + Vector3.up * raycastHeight;

        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, raycastHeight * 2f, groundMask, QueryTriggerInteraction.Ignore))
        {
            point = hit.point;
            normal = hit.normal;
            return true;
        }

        point = p;
        normal = Vector3.up;
        return false;
    }

    Quaternion GetRotation(Vector3 normal)
    {
        Quaternion yaw = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        if (!alignToSlope) return yaw;
        return Quaternion.FromToRotation(Vector3.up, normal) * yaw;
    }

    #endregion
}