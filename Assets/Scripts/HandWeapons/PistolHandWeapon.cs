using UnityEngine;

public class PistolHandWeapon : HandWeapon
{
    protected override bool Shoot(Player player) => FireProjectile(muzzle.position, muzzle.forward);
}
