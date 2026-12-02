using UnityEngine;

[RequireComponent(typeof(InteractDetector))]
public class InteractHandler : MonoBehaviour
{
    private InteractDetector detector;

    void Awake() => detector = GetComponent<InteractDetector>();

    public void PerformInteract()
    {
        if(detector.curInteractable != null)
        {
            detector.curInteractable.Interact(gameObject);
        }
    }
}