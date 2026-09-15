using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AttackableTargetManager : MonoBehaviour
{
    public static AttackableTargetManager Instance;

    private readonly List<AttackableTarget> targets = new();

    public event Action<SpawnDirection> OnTargetsChanged;

    private void Awake()
    {
        Instance = this;
    }

    public void Register(AttackableTarget target)
    {
        if (!targets.Contains(target))
        {
            targets.Add(target);
            OnTargetsChanged?.Invoke(target.Direction);
        }
    }

    public void Unregister(AttackableTarget target)
    {
        targets.Remove(target);
    }

    public AttackableTarget GetTarget(SpawnDirection direction)
    {
        return targets
            .Where(x =>
                (x.Direction == direction || x.Direction == SpawnDirection.Everything) &&
                x.IsAvailable)
            .OrderBy(x => x.Tier)
            .FirstOrDefault();
    }

    public void NotifyTargetStateChanged(AttackableTarget target)
    {
        OnTargetsChanged?.Invoke(target.Direction);
    }

    public void RestoreBaseToFullHealth()
    {
        foreach (var target in new List<AttackableTarget>(targets))
            if (target != null && target.BelongsToBase && target.IsAlive)
                target.RestoreToFullHealth();
    }
}
