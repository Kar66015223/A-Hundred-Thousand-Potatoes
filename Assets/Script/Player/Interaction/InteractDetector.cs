using Unity.Netcode;
using UnityEngine;

public class InteractDetector : NetworkBehaviour
{
    private Camera cam;
    [SerializeField] private float interactRange = 5f;
    [SerializeField] private LayerMask interactableLayer;

    public IInteractable curInteractable = null;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
            return;

        cam = Camera.main;
    }

    void Update() => CheckInteractable();

    private void CheckInteractable()
    {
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