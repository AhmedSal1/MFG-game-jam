using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ModifierChest : MonoBehaviour, IInteractable
{
    [SerializeField] private ModifierBrain brain;

    [Header("Money")]
    [Tooltip("Set by MapSpawner. The value here is used only by chests placed by hand.")]
    [Min(0)] public int currentNeededMoney = 5;

    [Header("Amount of modifier in the chest")]
    [Min(0)] public int minItems = 1;
    [Min(0)] public int maxItems = 3;

    [Header("Spawn")]
    [Tooltip("Distance from the center of the chest.")]
    [Min(0.1f)] public float spawnRadius = 1.5f;

    [Header("Look at player")]
    [SerializeField] private Transform player;
    [Tooltip("Degrees per second.")]
    [SerializeField, Min(0f)] private float turnSpeed = 360f;
    [Tooltip("Use 90, -90 or 180 if the model's front is not its Z axis.")]
    [SerializeField] private float yawOffset = 0f;

    public event Action<ModifierChest> onOpened;

    private bool opened;

    private void OnEnable()
    {
        opened = false;

        if (brain == null)
            brain = FindFirstObjectByType<ModifierBrain>();

        FindPlayer();
    }

    private void Update()
    {
        if (player == null)
        {
            FindPlayer();
            if (player == null) return;
        }
    }

    private void FindPlayer()
    {
        if (player != null) return;

        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found != null) player = found.transform;
    }

    public void Interact()
    {
        Open();
    }

    public void Open()
    {
        if (opened) return;

        if (brain == null)
        {
            Debug.LogWarning("ModifierChest: ModifierBrain not found in the scene.", this);
            return;
        }

        DataManager data = DataManager.Instance;
        if (data == null)
        {
            Debug.LogWarning("ModifierChest: DataManager not found in the scene.", this);
            return;
        }

        if (!data.TryRemoveCoin(currentNeededMoney))
        {
            Debug.Log($"Not enough coins: {data.coin}/{currentNeededMoney}", this);
            return;
        }

        List<ModifierItem> items = brain.GetRandomSpawnableModifiers(minItems, maxItems);
        if (items.Count == 0) return; // nothing to give: don't charge the player

        data.RemoveCoin(currentNeededMoney);
        opened = true;

        float startAngle = Random.Range(0f, 360f);
        float step = 360f / items.Count;

        for (int i = 0; i < items.Count; i++)
        {
            float angle = (startAngle + step * i) * Mathf.Deg2Rad;
            SpawnModifier(items[i], angle);
        }

        onOpened?.Invoke(this);
        Destroy(gameObject);
    }

    private void SpawnModifier(ModifierItem item, float angleRad)
    {
        if (item.prefab == null)
        {
            Debug.LogWarning($"The modifier '{item.modifierName}' don't have a prefab.", item);
            return;
        }

        Vector3 offset = new Vector3(Mathf.Cos(angleRad), 0f, Mathf.Sin(angleRad));
        Vector3 position = transform.position + offset * spawnRadius;

        GameObject obj = Instantiate(item.prefab, position, Quaternion.identity);

        if (obj.TryGetComponent(out ModifierPickup pickup))
            pickup.Init(brain, item);
        else
            Debug.LogError($"The prefab of '{item.modifierName}' has no ModifierPickup on its root.", obj);
    }

    private void OnValidate()
    {
        if (maxItems < minItems) maxItems = minItems;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}