using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Effects/Damage", fileName = "Damage")]
public class DamageEffect : HitEffect
{
    public float damage;

    public override void Apply(Enemy enemy, Vector3 position)
    {
        if (enemy == null)
            return;

        enemy.TakeDamage(damage);
    }

}