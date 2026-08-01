using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Effects/Slow", fileName = "Slow")]
public class SlowEffect : HitEffect
{
    public float speed;

    public float duration;

    public override void Apply(Enemy enemy, Vector3 position)
    {
        if (enemy == null)
            return;

        enemy.SlowMovement(speed, duration);
    }
}
