using UnityEngine;

public class RangedWeaponInstance : WeaponInstance
{
    public int Magazine { get; private set; }
    public int Reserve { get; private set; }
    public bool IsReloading { get; private set; }

    private readonly RangedWeaponData data;
    private float reloadDoneTime;

    public RangedWeaponInstance(RangedWeaponData data) : base(data)
    {
        this.data = data;
        Magazine = data.magazineSize;
        Reserve = data.startingReserveAmmo;
    }

    public override bool TryAttack()
    {
        if (IsReloading)
            return false;

        if (Magazine <= 0)
        {
            Reload();
            return false;
        }

        if (!base.TryAttack())
            return false;

        Magazine--;
        return true;
    }

    public override void Reload()
    {
        if (IsReloading || Magazine == data.magazineSize || Reserve <= 0)
            return;

        IsReloading = true;
        reloadDoneTime = Time.time + data.reloadTime;
    }

    public override void Tick()
    {
        if (!IsReloading || Time.time < reloadDoneTime)
            return;

        int moved = Mathf.Min(data.magazineSize - Magazine, Reserve);
        Magazine += moved;
        Reserve -= moved;
        IsReloading = false;
    }

    public override void OnUnequipped() => IsReloading = false;
}