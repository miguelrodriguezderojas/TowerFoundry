using UnityEngine;

public class FlamethrowerVFX : MonoBehaviour
{
    [SerializeField]
    private ParticleSystem flameParticles;

    [SerializeField]
    private ParticleSystem sparkParticles;

    [SerializeField]
    private ParticleSystem smokeParticles;

    public void Initialize(Turret turret, ProjectileDefinition projectileDefinition)
    {
        float lifeTime = turret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentValue() / projectileDefinition.speed;

        SetMainParticles(lifeTime, projectileDefinition.speed);

        SetSparksParticles(lifeTime, projectileDefinition.speed);

        SetSmokeParticles(lifeTime, projectileDefinition.speed);
    }

    public void PlayParticles()
    {
        if (flameParticles.isEmitting)
            return;

        flameParticles.Play();
    }

    public void StopParticles()
    {
        if (!flameParticles.isEmitting)
            return;

        flameParticles.Stop();
    }

    private void SetMainParticles(float lifeTime, float projectileSpeed)
    {
        var main = flameParticles.main;

        main.startLifetime = new ParticleSystem.MinMaxCurve(lifeTime * 0.9f, lifeTime * 1.1f);

        main.startSpeed = new ParticleSystem.MinMaxCurve(projectileSpeed * 0.9f, projectileSpeed * 1.1f);
    }

    private void SetSparksParticles(float lifeTime, float projectileSpeed)
    {
        var main = sparkParticles.main;

        main.startLifetime = new ParticleSystem.MinMaxCurve(lifeTime * 0.9f, lifeTime * 1.1f);

        main.startSpeed = new ParticleSystem.MinMaxCurve(projectileSpeed * 0.9f, projectileSpeed * 1.1f);
    }

    private void SetSmokeParticles(float lifeTime, float projectileSpeed)
    {
        var main = smokeParticles.main;

        main.startLifetime = new ParticleSystem.MinMaxCurve(lifeTime * 0.9f, lifeTime * 1.1f);

        main.startSpeed = new ParticleSystem.MinMaxCurve(projectileSpeed * 0.9f, projectileSpeed * 1.1f);
    }
}
