using System.Collections.Generic;
using UnityEngine;

public class AreaOfEffect : MonoBehaviour, IPoolablePrefab
{
    [SerializeField]
    private AoEStats aoEStats;

    [SerializeField] 
    private SphereCollider areaTrigger;

    [SerializeField] 
    private AreaOfEffectVisuals visuals;

    [SerializeField] 
    private LayerMask groundMask;

    [SerializeField, Min(0.01f)] 
    private float fadeOutDuration = 0.4f;

    private List<Enemy> affectedEnemies = new List<Enemy>();
    private float elapsed;
    private bool initialized;
    private bool expired;

    private PrefabPool pool;

    private void Start()
    {
        // Also support the example instance placed directly in the scene.
        if (!initialized)
            InitializeAoE(aoEStats);
    }

    public void InitializeAoE(AoEStats aoEStats)
    {
        this.aoEStats = aoEStats;

        this.aoEStats.AoERadius = aoEStats.AoERadius;

        this.aoEStats.AoEDuration = aoEStats.AoEDuration ;

        affectedEnemies.Clear();

        elapsed = 0f;
        expired = false;
        initialized = true;

        // The impact may be on an enemy's body; anchor the zone to the floor below it.
        if (Physics.Raycast(transform.position + Vector3.up * 2f, Vector3.down, out RaycastHit ground, 100f, groundMask, QueryTriggerInteraction.Ignore))
            transform.position = ground.point;

        Vector3 scale = areaTrigger.transform.lossyScale;
        float maxScale = Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
        areaTrigger.radius = this.aoEStats.AoERadius / Mathf.Max(0.001f, maxScale);
        areaTrigger.enabled = true;

        visuals.Play(this.aoEStats.AoERadius);            
    }

    private void Update()
    {
        if (!initialized)
            return;

        elapsed += Time.deltaTime;
        if (!expired && elapsed >= aoEStats.AoEDuration)
        {
            expired = true;
            if (areaTrigger != null) areaTrigger.enabled = false;
            if (visuals != null) visuals.StopEmitting();
        }

        float opacity = expired ? 1f - Mathf.Clamp01((elapsed - aoEStats.AoEDuration) / fadeOutDuration) : Mathf.Clamp01(elapsed / Mathf.Min(0.12f, aoEStats.AoEDuration));


        visuals.SetOpacity(opacity);

        if (elapsed >= aoEStats.AoEDuration + fadeOutDuration)
            pool.Return(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!initialized || expired)
            return;

        Enemy enemy = other.GetComponentInParent<Enemy>();

        if (enemy == null)
            return;

        if (affectedEnemies.Contains(enemy))
            return;

        affectedEnemies.Add(enemy);

        EnemyAffecter.ApplyDamage(aoEStats.Damage, enemy);

        EnemyAffecter.ApplySlow(aoEStats.Slow, aoEStats.SlowDuration, enemy);

        EnemyAffecter.ApplyDot(aoEStats.DoT, aoEStats.DoTDuration, enemy);
    }

    public void InitializePool(PrefabPool prefabPool)
    {
        pool = prefabPool;
    }

    public void OnRent()
    {
        gameObject.SetActive(true);
    }

    public void OnReturn()
    {
        initialized = false;

        gameObject.SetActive(false);
    }
}
