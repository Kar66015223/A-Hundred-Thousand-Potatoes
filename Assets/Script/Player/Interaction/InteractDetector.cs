using Unity.Netcode;
using UnityEngine;

public class InteractDetector : NetworkBehaviour
{
    [SerializeField] private float interactRange = 5f;
    [SerializeField] private LayerMask interactableLayer;

    public IInteractable curInteractable = null;

    void Update()
    {
        if (!IsOwner)
            return;
            
        CheckInteractable();
    }

    private void CheckInteractable()
    {
        Camera cam = Camera.main;
        if(cam == null)
        {
            curInteractable = null;
            return;
        }

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactableLayer))
        {
            IInteractable interactable = hit.collider.GetComponentInParent<IInteractable>();
            curInteractable = interactable;
        }
        else
        {
            curInteractable = null;
        }
    }
}