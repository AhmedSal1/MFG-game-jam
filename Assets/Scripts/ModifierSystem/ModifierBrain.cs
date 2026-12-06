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
    public List<ModifierItem> activeModifiers = new List<ModifierItem>();

    public List<ModifierItem> UnlockedModifier = new List<ModifierItem>();

}
