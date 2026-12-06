using System;
using System.Collections.Generic;
using UnityEngine;

public enum ModifierRarity
{
    Common,
    Uncommon,
    Rare,
    Epic,
    Legendary
}

public enum ModifierType
{
    speedBoost,
    attackBoost,
    defenseBoost,
    healthBoost,

    // Add more modifier types as needed
}

public class ModifierBrain : MonoBehaviour
{
    [Header("List of all modifiers")]
    [Tooltip("List of the uquipped modifiers")]
    public List<ModifierItem> activeModifiers = new List<ModifierItem>();

    [Tooltip("List of the unlocked modifiers")]
    public List<ModifierItem> UnlockedModifier = new List<ModifierItem>();

    [Tooltip("List of the locked modifiers")]
    public List<ModifierItem> LockedModifier = new List<ModifierItem>();

    [Header("Modifier System Settings")]
    [Min(1)] public int maxActiveModifiers = 3;

    [Header("Rarity Weight")]
    public float commonWeight = 50f;
    public float uncommonWeight = 30f;
    public float rareWeight = 15f;
    public float epicWeight = 4f;
    public float legendaryWeight = 1f;

    // Event to notify when a modifier is activated or deactivated or unclocked ecc..
    public event Action<ModifierItem> OnModifierUnclocked;
    public event Action<ModifierItem> OnModifierActivated;
    public event Action<ModifierItem> OnModifierDeactivated;

    public bool IsActiveFull => activeModifiers.Count >= maxActiveModifiers;

    // Query
    public bool IsLocked(ModifierItem item) => item != null && LockedModifier.Contains(item);
    public bool IsUnlocked(ModifierItem item) => item != null && UnlockedModifier.Contains(item);
    public bool IsActive(ModifierItem item) => item != null && activeModifiers.Contains(item);

    // Unlock Methods

    public bool UnlockModifier(ModifierItem item)
    {
        if(item == null || !LockedModifier.Contains(item))
            return false;

        LockedModifier.Remove(item);

        if(!UnlockedModifier.Contains(item))
        {
            UnlockedModifier.Add(item);
        }

        OnModifierUnclocked?.Invoke(item);
        return true;
    }

    // activate & deactivate Methods

    public bool ActivateModifier(ModifierItem item)
    {
        if (item == null) return false;
        if (!UnlockedModifier.Contains(item)) return false;
        if(activeModifiers.Contains(item)) return false;
        if (IsActiveFull) return false;
        
        activeModifiers.Add(item);
        OnModifierActivated?.Invoke(item);
        return true;
    }

    public bool DeactivateModifier(ModifierItem item)
    {
        if(item == null || !activeModifiers.Remove(item)) return false;

        OnModifierDeactivated?.Invoke(item);
        return true;
    }

    public bool SwapModifier(ModifierItem toAdd)
    {
        if (toAdd == null || !IsUnlocked(toAdd) || IsActive(toAdd)) return false;

        if(!IsActiveFull)
            return ActivateModifier(toAdd);

        ModifierItem lowest = GetLowerRarityActive();
        if(lowest == null) return false;

        DeactivateModifier(lowest);
        return ActivateModifier(toAdd);
    }

    private ModifierItem GetLowerRarityActive()
    {
        ModifierItem lowest = null;
        foreach (var modifier in activeModifiers)
        {
            if(modifier == null) continue;
            if(lowest == null || modifier.rarity < lowest.rarity)
            {
                lowest = modifier;
            }
        }
        return lowest;
    }

    // Spawn Modifier Methods

    // Returns one modifier
    public ModifierItem GetRandomSpawnableModifier()
    {
        List<ModifierItem> pool = BuildSpawnPool();
        return PickWeighted(pool);
    }

    // Returns multiple modifiers, with a random count between min and max (inclusive)
    public List<ModifierItem> GetRandomSpawnableModifiers(int min, int max)
    {
        min = Mathf.Max(0, min);
        max = Mathf.Max(min, max);

        int count = UnityEngine.Random.Range(min, max + 1);
        List<ModifierItem> pool = BuildSpawnPool();
        List<ModifierItem> result = new List<ModifierItem>();

        for (int i = 0; i < count && pool.Count > 0; i++)
        {
            ModifierItem picked = PickWeighted(pool);
            if (picked == null) break;

            result.Add(picked);
            pool.Remove(picked);
        }

        return result;
    }

    private List<ModifierItem> BuildSpawnPool()
    {
        List<ModifierItem> pool = new List<ModifierItem>();
        foreach (ModifierItem m in UnlockedModifier)
        {
            if (m == null) continue;
            if (activeModifiers.Contains(m)) continue;
            pool.Add(m);
        }
        return pool;
    }

    private ModifierItem PickWeighted(List<ModifierItem> pool)
    {
        float totalWeight = 0f;
        foreach (ModifierItem m in pool)
            totalWeight += GetWeight(m.rarity);

        if (pool.Count == 0 || totalWeight <= 0f) return null;

        float roll = UnityEngine.Random.Range(0f, totalWeight);
        foreach (ModifierItem m in pool)
        {
            roll -= GetWeight(m.rarity);
            if (roll <= 0f) return m;
        }
        return pool[pool.Count - 1];
    }

    private float GetWeight(ModifierRarity rarity)
    {
        switch (rarity)
        {
            case ModifierRarity.Common: return commonWeight;
            case ModifierRarity.Uncommon: return uncommonWeight;
            case ModifierRarity.Rare: return rareWeight;
            case ModifierRarity.Epic: return epicWeight;
            case ModifierRarity.Legendary: return legendaryWeight;
            default: return 1f;
        }
    }

    private void OnValidate()
    {
        foreach (ModifierItem m in activeModifiers)
        {
            if (m == null) continue;
            if (!UnlockedModifier.Contains(m)) UnlockedModifier.Add(m);
        }
        foreach (ModifierItem m in UnlockedModifier)
        {
            if (m != null) UnlockedModifier.Remove(m);
        }

        while (activeModifiers.Count > maxActiveModifiers)
            activeModifiers.RemoveAt(activeModifiers.Count - 1);
    }
}
