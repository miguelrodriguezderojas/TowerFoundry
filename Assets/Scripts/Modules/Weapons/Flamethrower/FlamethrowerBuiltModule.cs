using UnityEngine;

public class FlamethrowerBuiltModule : MachineGunBuiltModule
{
    [SerializeField]
    private ParticleSystem flameParticles;

    public override void Initialize(Turret turret)
    {
        float lifeTime = turret.stats.Range / projectileDefinition.speed;

        var main = flameParticles.main;
        main.startLifetime = lifeTime;
        main.startSpeed = projectileDefinition.speed;
    }

    public override void SetAttackingTarget(bool attackingTarget)
    {
        base.SetAttackingTarget(attackingTarget);

        if (attackingTarget)
            TryTurnOnParticles();
        else
            TryTurnOffParticles();
    }

    private void TryTurnOnParticles()
    {
        if (flameParticles.isEmitting)
            return;

        flameParticles.Play();
    }

    private void TryTurnOffParticles()
    {
        if (!flameParticles.isEmitting)
            return;

        flameParticles.Stop();
    }
}
