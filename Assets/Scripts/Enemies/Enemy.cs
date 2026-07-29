using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform aimOrigin;

    [SerializeField]
    private float hitPoints = 100;

    private void Start()
    {
        EnemyManager.Instance.enemies.Add(this);
    }

    public void TakeDamage(float amount)
    {
        hitPoints -= amount;

        Debug.Log(hitPoints);

        if (hitPoints <= 0)
            Die();
    }

    private void Die()
    {
        EnemyManager.Instance.enemies.Remove(this);
        gameObject.SetActive(false);
    }
}
