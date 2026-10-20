using Unity.AI.Assistant.Agents;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using UnityEngine;

public class EnemyAnimator
{
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private static readonly int MoveHash = Animator.StringToHash("Move");

    private static readonly int StopHash = Animator.StringToHash("Stop");

    private static readonly int MovementSpeedMultiplierHash = Animator.StringToHash("MovementSpeedMultiplier");

    private GameObject deathParticlesPrefab;
    private Transform deathParticlesOrigin;

    private PrefabPool deathParticlesPool;

    private Enemy enemy;

    private Animator animator;

    private float runAnimationSpeed;

    public EnemyAnimator(Enemy enemy)
    {
        this.enemy = enemy;

        animator = enemy.Animator;

        deathParticlesPrefab = enemy.DeathParticlesPrefab;

        deathParticlesOrigin = enemy.DeathParticlesOrigin;

        runAnimationSpeed = enemy.RunAnimationSpeed;

        //animator.Update(0f);
        //animator.ResetTrigger(MoveHash);
        //animator.ResetTrigger(AttackHash);
        //animator.ResetTrigger(StopHash);
    }

    public void Tick()
    {
        UpdateAnimator();
    }

    public void StartAttackAnimation()
    {
        animator.ResetTrigger(MoveHash);
        animator.ResetTrigger(StopHash);

        animator.SetTrigger(AttackHash);
    }

    public void StartMoveAnimation()
    {
        animator.ResetTrigger(StopHash);
        animator.ResetTrigger(AttackHash);

        animator.SetTrigger(MoveHash);
    }

    public void StartIdleAnimation()
    {
        animator.ResetTrigger(MoveHash);
        animator.ResetTrigger(AttackHash);

        animator.SetTrigger(StopHash);
    }

    private void UpdateAnimator()
    {
        float realSpeed = enemy.enemySpeedMagnitud;

        float multiplier = runAnimationSpeed > 0f
            ? realSpeed * runAnimationSpeed
            : 1f;

        animator.SetFloat(
            MovementSpeedMultiplierHash,
            multiplier,
            0.1f,
            Time.deltaTime
        );
    }

    //public void PlayDeathVfx()
    //{
    //    if (deathParticlesPrefab != null && deathParticlesOrigin != null)
    //    {
    //        if(deathParticlesPool == null || deathParticlesPool.Prefab)

    //        ParticleEffectPool.Play(deathParticlesPrefab, deathParticlesOrigin.position, deathParticlesOrigin.rotation, deathParticlesOrigin.localScale);
    //    }
    //}
}
