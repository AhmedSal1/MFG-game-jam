using UnityEngine;

public class AddItem : MonoBehaviour
{
    public static AddItem instance;
    public PlayerItemHandeler itemhandler;

    void Awake()
    {
        instance = this;
        if (itemhandler == null)
            itemhandler = GetComponent<PlayerItemHandeler>();
    }

    // Usato dalla chest: crea l'oggetto e lo stacca direttamente sul player
    public void GiveItem(ItemSO so)
    {
        if (so == null || itemhandler == null) return;
        addItem(itemhandler, AssignItem(so.item));
    }

    public void addItem(PlayerItemHandeler itemHandeler, ItemBase item)
    {
        foreach (ItemList i in itemHandeler.items)
        {
            if (i.name == item.GetName())
            {
                i.stacks += 1;
                i.item.StartStack(itemHandeler.gameObject);
                return;
            }
        }
        ItemList itemToAdd = new ItemList(item, item.GetName(), 1);
        itemHandeler.items.Add(itemToAdd);
        itemHandeler.AddItemToUpdate(itemToAdd);
    }

    public ItemBase AssignItem(items item)
    {
        switch (item)
        {
            case items.test:
                return new test();
            case items.ExtraJump:
                return new ExtraJump();
            case items.SpeedUp:
                return new SpeedUp();
            case items.ShockWaveSpawner:
                return new ShockWaveSpawner();
            case items.HpReageon:
                return new HealthRegen();
            case items.AddHp:
                return new HpIncrease();
            default:
                return new test();
        }
    }
}

public enum items
{
    test,
    ExtraJump,
    SpeedUp,
    ShockWaveSpawner,
    HpReageon,
    AddHp
}