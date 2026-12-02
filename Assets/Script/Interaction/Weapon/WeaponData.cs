using UnityEngine;

[CreateAssetMenu(
    fileName = "NewWeaponData",
    menuName = "ScriptableObject/Weapon Data"
)]

public class WeaponData : ScriptableObject
{
    public string weaponName;
}