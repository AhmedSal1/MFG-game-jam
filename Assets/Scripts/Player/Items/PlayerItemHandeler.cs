using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItemHandeler : MonoBehaviour
{
    public List<ItemList> items = new List<ItemList>();

    public void AddItemToUpdate(ItemList item)
    {
        item.item.Start(gameObject);
        StartCoroutine(itemUpdate(item));
    }
    public void RemoveStack(ItemBase item)
    {
        ItemList itemList = items.Find(i => i.name == item.GetName());
        if (itemList == null) return;

        itemList.stacks--;

        if (itemList.stacks <= 0)
        {
            items.Remove(itemList);
            itemList.item.Remove(gameObject);
        }
    }
    IEnumerator itemUpdate(ItemList item)
    {
        while (item.stacks > 0)
        {
            item.item.Update(gameObject, item.stacks);
            if (item.stacks <= 0) 
            {
                yield break;
            }

            float cooldown = Mathf.Max(0.01f, item.item.CoolDown(item.stacks));
            yield return new WaitForSeconds(cooldown);
        }
    }
}
