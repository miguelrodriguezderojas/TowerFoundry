using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    public Transform aimOrigin;

    private float currentHealth = 100;

    [SerializeField]
    private ScrewSpawner screwsSpawner;

    [HideInInspector]
    public EnemyDefinition definition;

    private EnemyPathFollower pathFollower;

    private void Awake()
    {
        pathFollower = new EnemyPathFollower();
    }

    public void Initialize(EnemyDefinition definition, PathDefinition path)
    {
        this.definition = definition;

        currentHealth = definition.maxHealth;

        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        pathFollower.Initialize(path, this.definition.moveSpeed, agent);

        EnemyManager.Instance.Register(this);
    }

    private void Update()
    {
        pathFollower?.Tick();
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        EnemyManager.Instance.Unregister(this);
        screwsSpawner.Spawn(transform.position, definition.screwsReward);
        gameObject.SetActive(false);
    }
}
