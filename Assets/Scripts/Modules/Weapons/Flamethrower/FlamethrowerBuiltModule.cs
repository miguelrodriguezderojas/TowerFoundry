using UnityEngine;

public class FlamethrowerBuiltModule : MachineGunBuiltModule
{
    [SerializeField]
    private FlamethrowerVFX flameParticles;

    public override void Initialize(Turret turret)
    {
        flameParticles.Initialize(turret, projectileDefinition);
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
        flameParticles.PlayParticles();
    }

    private void TryTurnOffParticles()
    {
        flameParticles.StopParticles();
    }
}
