using UnityEngine;
using TMPro;
using Unity.Netcode;

[RequireComponent(typeof(NetworkObject))]
public class WeaponPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private WeaponData data;
    [SerializeField] private TMP_Text floatingText;

    public GameObject Owner => gameObject;
    public WeaponData Data => data;

    void Awake()
    {
        if (floatingText != null)
            floatingText.text = data.weaponName;
    }
    
    public void Interact(GameObject interactor)
    {
        if (interactor.TryGetComponent(out PlayerWeapon weapon))
            weapon.RequestPickup(GetComponent<NetworkObject>());
    }
}