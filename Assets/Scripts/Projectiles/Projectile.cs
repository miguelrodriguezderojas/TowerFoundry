using System.Collections;
using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
    [SerializeField]
    protected Rigidbody rb;

    [SerializeField]
    protected float speed;

    [SerializeField]
    protected float lifetime = 10f;

    public float Lifetime => lifetime;

    private ProjectilePool projectilePool;

    private IEnumerator coroutine;



    public void SetPool(ProjectilePool projectilePool)
    {
        this.projectilePool = projectilePool;
    }

    public virtual void Initialize(Enemy enemy)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        coroutine = EndLifetime(lifetime);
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
}
