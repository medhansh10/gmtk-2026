using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactLayer;
    [SerializeField] private InteractionUI interactionUI;

    private Interactable currentInteractable;

    private void Update()
    {
        CheckInteraction();
    }

    private void CheckInteraction()
    {
        currentInteractable = null;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayer))
        {
            Interactable interactable = hit.collider.GetComponent<Interactable>();

            if (interactable != null)
            {
                currentInteractable = interactable;
                interactionUI.Show(hit.transform);
                return;
            }
        }

        interactionUI.Hide();
    }

    public void OnInteract(InputValue value)
    {
        Debug.Log("Interact Pressed");

        if (!value.isPressed)
            return;

        if (currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }
}