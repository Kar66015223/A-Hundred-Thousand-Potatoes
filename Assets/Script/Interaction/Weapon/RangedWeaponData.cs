using UnityEngine;

[CreateAssetMenu(fileName = "NewRangedWeapon", menuName = "ScriptableObject/Ranged Weapon")]
public class RangedWeaponData : WeaponData
{
    [Header("Firing")]
    public float fireRate = 5f;
    public int magazineSize = 12;
    public int startingReserveAmmo = 48;
    public float reloadTime = 1.5f;

    [Header("Projectile")]
    public Projectile projectilePrefab;
    public float projectileSpeed = 30f;
    public float projectileGravity = 0f;

    public override float Cooldown => 1f / fireRate;
    public override WeaponInstance CreateWeaponInstance() => new RangedWeaponInstance(this);

    public override void ServerAttack(PlayerWeapon attacker, Vector3 origin, Vector3 direction)
    {
        Projectile projectile = Instantiate(projectilePrefab, origin, Quaternion.LookRotation(direction));
        projectile.Init(direction * projectileSpeed, projectileGravity, damage);
        projectile.NetworkObject.Spawn(true);
    }
}