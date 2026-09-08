using UnityEngine;
using UnityEngine.UIElements;

public class PistolHandWeapon : HandWeapon
{
    protected override void Shoot(Player player)
    {
        Projectile projectile = projectilePool.GetProjectile();

        projectile.transform.SetPositionAndRotation(muzzle.position, Quaternion.LookRotation(muzzle.forward));

        Projectile projectileComponent = projectile.GetComponent<Projectile>();

        if (projectileComponent != null)
            projectileComponent.Initialize(muzzle.forward);
    }
}
