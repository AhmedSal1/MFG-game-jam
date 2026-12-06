using UnityEngine;

public class ModifierPickup : MonoBehaviour, IInteractable
{
    public ModifierItem item;
    private ModifierBrain brain;

    public void Init(ModifierBrain brain, ModifierItem item)
    {
        this.brain = brain;
        this.item = item;
    }

    public void Interact()
    {
        if (brain.SwapModifier(item))
            Destroy(gameObject);
    }
}