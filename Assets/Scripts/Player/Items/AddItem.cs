using UnityEngine;

public class AddItem : MonoBehaviour
{
    public static AddItem instance;
    void Awake()
    {
        instance = this;
    }
    public PlayerItemHandeler itemhandler;
    //for testing u fucker
    void Start()
    {
        itemhandler = GetComponent<PlayerItemHandeler>();
        addItem(itemhandler,AssignItem(items.test));
    }

    public void addItem(PlayerItemHandeler itemHandeler, ItemBase item)
    {
        foreach (ItemList i in itemHandeler.items)
        {
            if(i.name == item.GetName())
            {
                i.stacks += 1;
                i.item.StartStack(itemHandeler.gameObject);
                return;
            }
        }
        ItemList itemToAdd = new ItemList(item,item.GetName(),1);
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
