using UnityEngine;

public class AddItem : MonoBehaviour
{
    public static AddItem instance;
    void Awake()
    {
        instance = this;
    }
    
    //for testing u fucker
    void Start()
    {
        PlayerItemHandeler itemhandler = GetComponent<PlayerItemHandeler>();
        addItem(itemhandler,AssignItem(items.test));
    }

    public void addItem(PlayerItemHandeler itemHandeler, ItemBase item)
    {
        foreach (ItemList i in itemHandeler.items)
        {
            if(i.name == item.GetName())
            {
                i.stacks += 1;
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
            default:
                return new test();
        }
    }
}
public enum items
{
    test
}
