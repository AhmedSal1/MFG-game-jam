using System.Collections.Generic;
using UnityEngine;

public class ModifierChest : MonoBehaviour, IInteractable
{
    [SerializeField] private ModifierBrain brain;

    [Header("Amount of modifier in the chest")]
    [Min(0)] public int minItems = 1;
    [Min(0)] public int maxItems = 3;

    [Header("Spawn")]
    [Tooltip("Distance from the center of the chest.")]
    [Min(0.1f)] public float spawnRadius = 1.5f;

    private bool opened;

    public void Interact()
    {
        Open();
    }

    public void Open()
    {
        if (opened) return;
        opened = true;

        List<ModifierItem> items = brain.GetRandomSpawnableModifiers(minItems, maxItems);
        if (items.Count == 0) return;

        float startAngle = Random.Range(0f, 360f);
        float step = 360f / items.Count;

        for (int i = 0; i < items.Count; i++)
        {
            float angle = (startAngle + step * i) * Mathf.Deg2Rad;
            SpawnModifier(items[i], angle);
        }
    }

    private void SpawnModifier(ModifierItem item, float angleRad)
    {
        if (item.prefab == null)
        {
            Debug.LogWarning($"The modifier '{item.modifierName}' don't have a prefab.", item);
            return;
        }

        Vector3 offset = new Vector3(Mathf.Cos(angleRad), Mathf.Sin(angleRad), 0f);
        Vector3 position = transform.position + offset * spawnRadius;

        GameObject obj = Instantiate(item.prefab, position, Quaternion.identity);

        if (obj.TryGetComponent(out ModifierPickup pickup))
            pickup.Init(brain, item);
        else
            Debug.LogError($"Il prefab di '{item.modifierName}' non ha ModifierPickup sulla radice.", obj);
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
