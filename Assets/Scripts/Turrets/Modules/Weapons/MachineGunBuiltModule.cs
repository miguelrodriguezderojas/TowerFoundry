using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    protected override void Shoot(Enemy target)
    {
        GameObject instance = Instantiate(
            projectile,
            muzzleOrigin.position,
            muzzleOrigin.rotation);

        Bullet projectileComponent = instance.GetComponent<Bullet>();

        if (projectileComponent != null)
            projectileComponent.Initialize(target);
    }
}
