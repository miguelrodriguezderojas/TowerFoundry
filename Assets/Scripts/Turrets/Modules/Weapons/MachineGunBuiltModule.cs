using UnityEngine;

public class MachineGunBuiltModule : WeaponBuiltModule
{
    protected override void Shoot()
    {
        Projectile projectile = projectilePool.GetProjectile();

        projectile.transform.SetPositionAndRotation(muzzleOrigin.position, muzzleOrigin.rotation);

        Bullet projectileComponent = projectile.GetComponent<Bullet>();

        if (projectileComponent != null)
            projectileComponent.Initialize(muzzleOrigin.forward);
    }
}
