using UnityEngine;

public class Bullet : Projectile
{
    public override void Initialize(Enemy enemy)
    {
        Vector3 direction = (enemy.aimOrigin.position - transform.position).normalized;

        rb.AddForce(direction * speed);

        base.Initialize(enemy);
    }
}
