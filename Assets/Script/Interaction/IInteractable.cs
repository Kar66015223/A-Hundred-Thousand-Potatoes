using UnityEngine;

public interface IInteractable
{
    GameObject Owner { get; }
    void Interact(GameObject interactor);
}