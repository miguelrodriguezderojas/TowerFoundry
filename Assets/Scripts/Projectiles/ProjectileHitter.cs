using UnityEngine;

public class ProjectileHitter : MonoBehaviour
{
    [SerializeField]
    private Projectile projectile;

    private void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.GetComponentInParent<Enemy>();

        Vector3 impactPoint = other.ClosestPoint(transform.position);

        projectile.OnHit(enemy, impactPoint);
    }
}
