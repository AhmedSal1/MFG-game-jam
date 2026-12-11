using UnityEngine;

[System.Serializable]
public class ItemList
{
    public ItemBase item;
    public string name;
    public int stacks;

    public ItemList(ItemBase newItem, string newName,int newStacks)
    {
        item = newItem;
        name = newName;
        stacks = newStacks;
    }
}
