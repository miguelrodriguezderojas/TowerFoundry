using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hit Effects/Stun", fileName = "Stun")]
public class StunEffect : HitEffect
{
    public float duration;

    public override void Apply(Enemy enemy, Vector3 position)
    {
        if (enemy == null)
            return;

        enemy.StopMovement(duration);
    }
}
