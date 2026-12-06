using UnityEngine;

public class ModifierEffectApplier : MonoBehaviour
{
    [SerializeField] private ModifierBrain brain;

    private void OnEnable()
    {
        brain.OnModifierActivated += Apply;
        brain.OnModifierDeactivated += Remove;
    }

    private void OnDisable()
    {
        brain.OnModifierActivated -= Apply;
        brain.OnModifierDeactivated -= Remove;
    }

    private void Apply(ModifierItem item)
    {
        DataManager.Instance.AddToData(KeyFor(item.type), item.additionalValue);
    }

    private void Remove(ModifierItem item)
    {
        DataManager.Instance.AddToData(KeyFor(item.type), -item.additionalValue);
    }

    private string KeyFor(ModifierType type)
    {
        switch (type)
        {
            case ModifierType.attackBoost: return "attack";
            case ModifierType.defenseBoost: return "defense";
            case ModifierType.speedBoost: return "speed";
            case ModifierType.healthBoost: return "health";
            default: return null;
        }
    }
}
