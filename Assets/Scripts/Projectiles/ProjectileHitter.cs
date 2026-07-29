using UnityEngine;

public class ProjectileHitter : MonoBehaviour
{
    [SerializeField]
    private Projectile projectile;

    private void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy == null)
            return;

        projectile.OnHit(enemy);
    }
}
