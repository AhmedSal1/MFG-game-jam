using UnityEngine;

public class InteractionSystem : MonoBehaviour
{
    public float maxDistance = 10f;
    public IInteractable currentObject;

    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        CheckForInteractable();
        HandleInteractionInput();
    }

    void CheckForInteractable()
    {
        RaycastHit hit;

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, maxDistance))
        {
            if (hit.collider.gameObject.TryGetComponent<IInteractable>(out IInteractable interactable))
            {
                currentObject = interactable;

                return;
            }
        }

        currentObject = null;
    }

    void HandleInteractionInput()
    {
        if (currentObject != null && InputManger.interactWasPressed)
        {
            currentObject.Interact();
        }
    }
}
