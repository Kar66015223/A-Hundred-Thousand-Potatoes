using UnityEngine;

public class WeaponInstance
{
    public WeaponData Data { get; }
    private float nextAttackTime;

    public WeaponInstance(WeaponData data) => Data = data;

    public virtual bool TryAttack()
    {
        if (Time.time < nextAttackTime)
            return false;

        nextAttackTime = Time.time + Data.Cooldown;
        return true;
    }

    public virtual void Tick() {}
    public virtual void Reload() {}
    public virtual void OnUnequipped() {}
}