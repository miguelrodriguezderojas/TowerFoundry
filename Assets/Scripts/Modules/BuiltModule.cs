using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class BuiltModule
{
    /// <summary>
    /// Manages logic of a module when placed in a turret
    /// </summary>

    private TurretModule turretModule;

    private TurretModule parentModule;
    public TurretModule ParentModule => parentModule;

    private Turret mountedTurret;
    public Turret MountedTurret => mountedTurret;

    private List<TurretModule> childModules = new List<TurretModule>();
    public List<TurretModule> ChildModules => childModules;

    private List<Anchorage> anchorages = new List<Anchorage>();
    public List<Anchorage> Anchorages => anchorages;

    private ParticleSystem spawnParticles;

    public BuiltModule(TurretModule turretModule, List<Anchorage> anchorages, ParticleSystem spawnParticles)
    {
        this.turretModule = turretModule;
        this.anchorages = anchorages;
        this.spawnParticles = spawnParticles;
    }

    public void SetParentModule(TurretModule parentModule)
    {
        this.parentModule = parentModule;
    }

    public void SetMountedTurret(Turret turret)
    {
        mountedTurret = turret;
    }

    public void AddChildModule(TurretModule turretModule)
    {
        childModules.Add(turretModule);
    }

    public void RemoveChildModule(TurretModule turretModule)
    {
        childModules.Remove(turretModule);
    }

    public void ResetTransform()
    {
        turretModule.transform.localPosition = Vector3.zero;
        turretModule.transform.localRotation = Quaternion.identity;
        turretModule.transform.localScale = Vector3.one;
    }

    public void PlaySpawnParticles()
    {
        if (spawnParticles != null) 
            spawnParticles.Play();
    }
}
