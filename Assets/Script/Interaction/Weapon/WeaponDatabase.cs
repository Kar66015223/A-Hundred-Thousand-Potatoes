using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDatabase", menuName = "ScriptableObject/Weapon Database")]
public class WeaponDatabase : ScriptableObject
{
    [SerializeField] private WeaponData[] weapons;

    public WeaponData Get(int id) => id >= 0 && id < weapons.Length ? weapons[id] : null;
    public int IdOf(WeaponData data) => System.Array.IndexOf(weapons, data);
}