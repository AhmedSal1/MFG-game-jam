using UnityEngine;

[CreateAssetMenu(fileName = "ModifierItem", menuName = "Scriptable Objects/ModifierItem")]
public class ModifierItem : ScriptableObject
{
    public string modifierName;
    public string description;
    public string IdModifier;
    public ModifierRarity rarity;
    public ModifierType type;
    public Sprite icon;
}
