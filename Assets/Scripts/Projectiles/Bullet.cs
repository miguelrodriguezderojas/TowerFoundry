using UnityEngine;

public class Bullet : Projectile
{
    public override void Initialize(Vector3 direction)
    {
        base.Initialize(direction);

        rb.AddForce(direction * projectileDefinition.speed);
    }
}
