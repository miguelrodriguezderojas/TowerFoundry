using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform aimOrigin;

    [SerializeField]
    private float hitPoints = 100;

    [SerializeField]
    private int screwsLoot = 20;

    [SerializeField]
    private ScrewSpawner screwsSpawner;

    private void Start()
    {
        EnemyManager.Instance.enemies.Add(this);
    }

    public void TakeDamage(float amount)
    {
        hitPoints -= amount;

        if (hitPoints <= 0)
            Die();
    }

    private void Die()
    {
        EnemyManager.Instance.enemies.Remove(this);
        screwsSpawner.Spawn(transform.position, screwsLoot);
        gameObject.SetActive(false);
    }
}
