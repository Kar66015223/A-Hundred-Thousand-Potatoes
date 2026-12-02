using UnityEngine;
using TMPro;

public class Weapon : MonoBehaviour, IInteractable
{
    public GameObject Owner => gameObject;
    [SerializeField] private WeaponData data;
    [SerializeField] private TMP_Text floatingText;

    void Awake()
    {
        if (floatingText != null)
            floatingText.text = data.weaponName;
    }

    public void Interact(GameObject interactor)
    {
        Debug.Log($"Interacted {data.weaponName}");
    }
}
