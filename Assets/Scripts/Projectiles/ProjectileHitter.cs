using UnityEngine;

public class ProjectileHitter : MonoBehaviour
{
    [SerializeField]
    private Projectile projectile;

    private void OnCollisionEnter(Collision collision)
    {
        Enemy enemy = collision.collider.GetComponentInParent<Enemy>();

        Vector3 impactPoint = collision.GetContact(0).point;

        projectile.OnHit(enemy, impactPoint);
    }
}
