using UnityEngine;

public class ItemTestTrigger : MonoBehaviour
{
    [SerializeField] ItemSO item;
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject == RefrenceManger.Instance.player.gameObject)
        {
            AddItem.instance.addItem(AddItem.instance.itemhandler,AddItem.instance.AssignItem(item.item));
        }
    }
}
