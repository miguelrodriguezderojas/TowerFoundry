using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    protected Rigidbody rb;

    private ProjectilePool projectilePool;

    private IEnumerator coroutine;

    public ProjectileDefinition projectileDefinition;

    [HideInInspector]
    public int remainingPiercings;

    [SerializeField]
    private ProjectileHitter hitter;

    public void SetPool(ProjectilePool projectilePool)
    {
        this.projectilePool = projectilePool;
    }

    public virtual void Initialize(Vector3 direction)
    {
        rb.linearVelocity = direction * projectileDefinition.speed;
        rb.angularVelocity = Vector3.zero;

        remainingPiercings = projectileDefinition.piercings;

        hitter.ResetIgnoredColliders();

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

    public virtual void OnHit(Enemy enemy, Vector3 impactPoint)
    {
        foreach (HitEffect effect in projectileDefinition.effects)
        {
            effect.Apply(enemy, impactPoint);
        }

        if(projectileDefinition.impactPrefab != null)
            Instantiate(projectileDefinition.impactPrefab, impactPoint, Quaternion.identity);

        remainingPiercings--;

        if (remainingPiercings < 0)
        {
            ReturnProjectile();
        }
    }
}
