using UnityEngine;

public static class EnemyAffecter
{
    public static void ApplyDamage(float directDamage, Enemy enemy)
    {
        if (directDamage > 0 && enemy != null)
            enemy.TakeDamage(directDamage);
    }

    public static void ApplySlow(float slow, float slowDuration, Enemy enemy)
    {
        if (slow > 0 && slowDuration > 0 && enemy != null)
        {
            MovementSlow movementSlow = new MovementSlow(slow, slowDuration);
            enemy.SlowMovement(movementSlow);
        }
    }

    public static void ApplyDot(float dot, float dotDuration, Enemy enemy)
    {
        if (dot > 0 && dotDuration > 0 && enemy != null)
            enemy.TakeDoTDamage(dot, dotDuration);
    }
}
