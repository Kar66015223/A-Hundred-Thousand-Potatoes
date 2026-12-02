using UnityEngine;

[RequireComponent(typeof(InteractDetector))]
public class InteractUI : MonoBehaviour
{
    private InteractDetector detector;
    private IInteractable lastInteractable;

    void Awake() => detector = GetComponent<InteractDetector>();

    void Update()
    {
        if (detector.curInteractable != lastInteractable)
        {
            ToggleOutline(lastInteractable, false);
            lastInteractable = detector.curInteractable;
            ToggleOutline(lastInteractable, true);
        }
    }
    
    private void ToggleOutline(IInteractable target, bool state)
    {
        if (target == null || target.Owner == null)
            return;

        Outline outline = target.Owner.GetComponentInChildren<Outline>();

        if (outline != null)
            outline.enabled = state;
    }
}