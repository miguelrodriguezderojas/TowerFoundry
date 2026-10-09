using System.Collections.Generic;
using UnityEngine;

public class AreaOfEffect : MonoBehaviour
{
    [SerializeField]
    private AoEStats aoEStats;

    private List<Enemy> affectedEnemies = new List<Enemy>();

    public void InitializeAoE(AoEStats aoEStats)
    {
        this.aoEStats = aoEStats;
    }

    private void OnTriggerEnter(Collider other)
    {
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
}
