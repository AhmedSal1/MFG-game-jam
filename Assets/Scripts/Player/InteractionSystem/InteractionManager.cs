using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    DataManager data = DataManager.Instance;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.GetComponent<IInteractable>() != null)
        {
            collision.gameObject.GetComponent<IInteractable>().Interact();
        }
    }
}
