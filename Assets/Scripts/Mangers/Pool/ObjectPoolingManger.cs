using UnityEngine;
using UnityEngine.Pool;
using System.Collections.Generic;
public class ObjectPoolingManger : MonoBehaviour
{
    //[SerializeField] bool _addToDontDestroyOnLoad = false;

    private GameObject _emptyHolder;

    private static GameObject _emptyBulletsHolder;
    private static GameObject _emptyEnemysHolder;
    private static GameObject _emptyGameObjHolder;

    private static Dictionary<GameObject, ObjectPool<GameObject>> _objectsPools;
    private static Dictionary<GameObject, GameObject> _cloneToPrefabMap;

    public enum PoolType
    {
        Bullets,
        Enemies,
        GameObjects
    }
    public static PoolType PoolingType;

    private void Awake()
    {
        _objectsPools = new Dictionary<GameObject, ObjectPool<GameObject>>();
        _cloneToPrefabMap = new Dictionary<GameObject, GameObject>();

        SetUpEmpties();
    }


    void SetUpEmpties()
    {
        _emptyHolder = new GameObject("Object Pools");

        _emptyBulletsHolder = new GameObject("Bullets");
        _emptyBulletsHolder.transform.SetParent(_emptyHolder.transform);

        _emptyEnemysHolder = new GameObject("Enemies");
        _emptyEnemysHolder.transform.SetParent(_emptyHolder.transform);

        _emptyGameObjHolder = new GameObject("GameObjs");
        _emptyGameObjHolder.transform.SetParent(_emptyHolder.transform);
    }

    private static void CreatePool(GameObject prefab, Vector3 pos, Quaternion rot, PoolType poolType = PoolType.GameObjects)
    {
        ObjectPool<GameObject> pool = new ObjectPool<GameObject>(createFunc: () => CreateObject(prefab, pos, rot, poolType), actionOnGet: onGetObject, actionOnRelease: onReleaseObject, actionOnDestroy: onDestroyObject);

        _objectsPools.Add(prefab, pool);
    }
    private static void CreatePool(GameObject prefab, Transform parent, Quaternion rot, PoolType poolType = PoolType.GameObjects)
    {
        ObjectPool<GameObject> pool = new ObjectPool<GameObject>(createFunc: () => CreateObject(prefab, parent, rot, poolType), actionOnGet: onGetObject, actionOnRelease: onReleaseObject, actionOnDestroy: onDestroyObject);

        _objectsPools.Add(prefab, pool);
    }
    private static GameObject CreateObject(GameObject prefab, Vector3 pos, Quaternion rot, PoolType poolType = PoolType.GameObjects)
    {
        prefab.SetActive(false);

        GameObject obj = Instantiate(prefab, pos, rot);

        prefab.SetActive(true);

        GameObject parentObject = SetParentObject(poolType);
        obj.transform.SetParent(parentObject.transform);

        return obj;
    }
    private static GameObject CreateObject(GameObject prefab, Transform parent, Quaternion rot, PoolType poolType = PoolType.GameObjects)
    {
        prefab.SetActive(false);

        GameObject obj = Instantiate(prefab, parent);

        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = rot;
        obj.transform.localScale = Vector3.one;

        prefab.SetActive(true);

        return obj;
    }
    private static void onGetObject(GameObject obj)
    {

    }
    private static void onReleaseObject(GameObject obj)
    {
        obj.SetActive(false);
    }
    private static void onDestroyObject(GameObject obj)
    {
        if (_cloneToPrefabMap.ContainsKey(obj))
        {
            _cloneToPrefabMap.Remove(obj);
        }
    }

    private static GameObject SetParentObject(PoolType poolType)
    {
        switch (poolType)
        {
            case PoolType.GameObjects:
                return _emptyGameObjHolder;
            case PoolType.Enemies:
                return _emptyEnemysHolder;
            case PoolType.Bullets:
                return _emptyBulletsHolder;
            default:
                return null;
        }
    }

    private static T SpawnObject<T>(GameObject objectToSpawn, Vector3 spawnPos, Quaternion spawnRot, PoolType poolType = PoolType.GameObjects) where T : Object
    {
        if (!_objectsPools.ContainsKey(objectToSpawn))
        {
            CreatePool(objectToSpawn, spawnPos, spawnRot, poolType);
        }
        GameObject obj = _objectsPools[objectToSpawn].Get();

        if (obj != null)
        {
            if (!_cloneToPrefabMap.ContainsKey(obj))
            {
                _cloneToPrefabMap.Add(obj, objectToSpawn);
            }
            obj.transform.position = spawnPos;
            obj.transform.rotation = spawnRot;
            obj.SetActive(true);

            if (typeof(T) == typeof(GameObject))
            {
                return obj as T;
            }

            T component = obj.GetComponent<T>();
            if (component == null)
            {
                Debug.LogError($"Object {objectToSpawn} doesnt have a component of type {typeof(T)}");
                return null;
            }

            return component;
        }

        return null;
    }

    public static T SpawnObject<T>(T typePrefab, Vector3 spawnPos, Quaternion spawnRot, PoolType poolType = PoolType.GameObjects) where T : Component
    {
        return SpawnObject<T>(typePrefab.gameObject, spawnPos, spawnRot, poolType);
    }

    public static GameObject SpawnObject(GameObject objectToSpawn, Vector3 spawnPos, Quaternion spawnRot, PoolType poolType = PoolType.GameObjects)
    {
        return SpawnObject<GameObject>(objectToSpawn, spawnPos, spawnRot, poolType);
    }

    private static T SpawnObject<T>(GameObject objectToSpawn, Transform parent, Quaternion spawnRot, PoolType poolType = PoolType.GameObjects) where T : Object
    {
        if (!_objectsPools.ContainsKey(objectToSpawn))
        {
            CreatePool(objectToSpawn, parent, spawnRot, poolType);
        }
        GameObject obj = _objectsPools[objectToSpawn].Get();

        if (obj != null)
        {
            if (!_cloneToPrefabMap.ContainsKey(obj))
            {
                _cloneToPrefabMap.Add(obj, objectToSpawn);
            }
            
            obj.transform.SetParent(parent);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = spawnRot;
            obj.SetActive(true);

            if (typeof(T) == typeof(GameObject))
            {
                return obj as T;
            }

            T component = obj.GetComponent<T>();
            if (component == null)
            {
                Debug.LogError($"Object {objectToSpawn} doesnt have a component of type {typeof(T)}");
                return null;
            }

            return component;
        }

        return null;
    }

    public static T SpawnObject<T>(T typePrefab, Transform parent, Quaternion spawnRot, PoolType poolType = PoolType.GameObjects) where T : Component
    {
        return SpawnObject<T>(typePrefab.gameObject, parent, spawnRot, poolType);
    }

    public static GameObject SpawnObject(GameObject objectToSpawn, Transform parent, Quaternion spawnRot, PoolType poolType = PoolType.GameObjects)
    {
        return SpawnObject<GameObject>(objectToSpawn, parent, spawnRot, poolType);
    }

    public static void ReturnObjectToPool(GameObject obj, PoolType poolType = PoolType.GameObjects)
    {
        if (_cloneToPrefabMap.TryGetValue(obj, out GameObject prefab))
        {
            GameObject parentObject = SetParentObject(poolType);

            if (obj.transform.parent != parentObject.transform)
            {
                obj.transform.SetParent(parentObject.transform);
            }

            if (_objectsPools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                pool.Release(obj);
            }
        }
        else
        {
            Debug.LogWarning("Trying to return an object that is not pooling: " + obj.name);
        }
    }
    public static bool IsPooled(GameObject obj)
    {
        return obj != null && _cloneToPrefabMap != null && _cloneToPrefabMap.ContainsKey(obj);
    }
}
