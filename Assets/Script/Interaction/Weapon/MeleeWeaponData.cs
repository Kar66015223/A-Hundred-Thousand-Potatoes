using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewMeleeWeapon", menuName = "ScriptableObject/Melee Weapon")]
public class MeleeWeaponData : WeaponData
{
    public float range = 2f;
    [Range(1f, 360f)] public float angle = 120f;
    public float attackCooldown = 0.5f;
    public LayerMask enemyMask;

    public override float Cooldown => attackCooldown;
    public override WeaponInstance CreateWeaponInstance() => new WeaponInstance(this);

    public override void ServerAttack(PlayerWeapon attacker, Vector3 origin, Vector3 direction)
    {
        Vector3 forward = Vector3.ProjectOnPlane(direction, Vector3.up);
        var alreadyHit = new HashSet<IDamageable>();

        foreach(Collider col in Physics.OverlapSphere(origin, range, enemyMask))
        {
            Vector3 toTarget = Vector3.ProjectOnPlane(col.bounds.center - origin, Vector3.up);

            if (Vector3.Angle(forward, toTarget) > angle * 0.5f)
                continue;

            IDamageable target = col.GetComponentInParent<IDamageable>();
            if (target != null && alreadyHit.Add(target))
                target.TakeDamage(damage);
        }
    }
}