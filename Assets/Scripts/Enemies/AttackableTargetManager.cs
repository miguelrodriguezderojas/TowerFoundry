using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AttackableTargetManager : MonoBehaviour
{
    public static AttackableTargetManager Instance;

    // Keep disabled structures registered so their DestroyableTargets can rebuild them.
    private readonly List<AttackableTarget> targets = new();

    public event Action OnTargetsUpdates;

    private void Awake()
    {
        Instance = this;
    }

    public void Register(AttackableTarget target)
    {
        if (!targets.Contains(target))
        {
            targets.Add(target);
            OnTargetsUpdates?.Invoke();
        }
    }

    public AttackableTarget GetTarget(SpawnDirection direction)
    {
        return targets
            .Where(x =>
                (x.Direction == direction || x.Direction == SpawnDirection.Everything) &&
                x.IsAttackable)
            .OrderBy(x => x.Tier)
            .FirstOrDefault();
    }

    public void NotifyTargetStateChanged()
    {
        OnTargetsUpdates?.Invoke();
    }

    public void RestoreBaseToFullHealth()
    {
        foreach (var target in new List<AttackableTarget>(targets))
            if (target != null && target.BelongsToBase)
                target.RestoreToFullHealth();
    }

    public void RecalculateUnlockStates()
    {
        foreach (AttackableTarget target in targets)
        {
            if (target == null)
                continue;

            bool shouldBeUnlocked = target.StartsUnlocked;

            if (!shouldBeUnlocked)
            {
                foreach (AttackableTarget source in targets)
                {
                    if (source == null || source.IsAlive)
                        continue;

                    if (source.UnlockOnDestroyed.Contains(target))
                    {
                        shouldBeUnlocked = true;
                        break;
                    }
                }
            }

            target.SetUnlocked(shouldBeUnlocked);
        }
    }
}
