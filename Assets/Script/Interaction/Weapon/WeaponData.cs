using UnityEngine;

public abstract class WeaponData : ScriptableObject
{
    public string weaponName;
    public float damage;
    public GameObject heldModelPrefab;

    public abstract float Cooldown { get; }
    public abstract WeaponInstance CreateWeaponInstance();
    public abstract void ServerAttack(PlayerWeapon attacker, Vector3 origin, Vector3 direction);
}