using System;
using UnityEngine;

public abstract class EnemyAttack
{
    protected EnemyCombat enemyCombat;

    protected EnemyAttackStats Stats => enemyCombat.Stats;

    public EnemyAttack(EnemyCombat enemyCombat)
    {
        this.enemyCombat = enemyCombat;
    }

    public abstract void PerformAttack(AttackableTarget target);
}

public enum EnemyAttackType
{
    Melee, 
    Ranged
}