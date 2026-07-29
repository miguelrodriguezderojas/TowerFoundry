using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb;

    [SerializeField]
    private float speed;

    public void Initialize(Enemy target)
    {
        Vector3 direction = target.aimOrigin.position - transform.position;

        rb.AddForce(direction * speed);
    }
}
