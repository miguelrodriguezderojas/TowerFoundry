using System.Collections;
using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
    [SerializeField]
    protected Rigidbody rb;

    private ProjectilePool projectilePool;

    private IEnumerator coroutine;

    public ProjectileDefinition projectileDefinition;

    public void SetPool(ProjectilePool projectilePool)
    {
        this.projectilePool = projectilePool;
    }

    public virtual void Initialize(Vector3 direction)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        coroutine = EndLifetime(projectileDefinition.lifetime);
        StartCoroutine(coroutine);
    }

    protected IEnumerator EndLifetime(float lifetime)
    {
        yield return new WaitForSeconds(lifetime);

        ReturnProjectile();
    }

    protected virtual void ReturnProjectile()
    {
        projectilePool.ReturnProjectile(this);
    }

    public virtual void OnHit(Enemy enemy)
    {
        if (enemy != null)
        {
            foreach (HitEffect effect in projectileDefinition.effects)
            {
                effect.Apply(enemy);
            }
        }

        ReturnProjectile();
    }
}
