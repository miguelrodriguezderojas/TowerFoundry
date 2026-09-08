using ProjectZima.PolygonModularTurretsPack;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurretCombat
{
    private Turret turret;

    private TurretTargetFinder targetFinder;

    public TurretTargetFinder TargetFinder => targetFinder;

    private TurretAimer turretAimer;

    public TurretAimer TurretAimer => turretAimer;

    private WeaponBuiltModule weaponBuiltModule;

    public WeaponBuiltModule WeaponBuiltModule => weaponBuiltModule;

    private FireBattery fireBattery;

    public FireBattery FireBattery => fireBattery;

    public bool combatActive = false;

    public TurretCombat(Turret turret)
    {
        this.turret = turret;

        targetFinder = new TurretTargetFinder(TargetFinderMode.ClosestEnemy, turret.transform);
        turretAimer = new TurretAimer();
    }

    public void Tick()
    {
        if (!combatActive || weaponBuiltModule == null || fireBattery == null)
            return;

        Enemy target = targetFinder.AcquireNewTarget(turret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentValue(), turret.turretStats.GetStatOfType(TurretStatType.RotationAngle).GetCurrentValue());

        bool targetAcquired = false;

        if (target != null)
        {
            Vector3 aimPoint = target.GetInterceptPosition(weaponBuiltModule.GetAimOrigin().position, weaponBuiltModule.projectileDefinition.speed, weaponBuiltModule.aimFloor);

            turretAimer.SetAimPoint(aimPoint, turret.turretStats.GetStatOfType(TurretStatType.RotationSpeed).GetCurrentValue());
            turretAimer.Tick();

            targetAcquired = turretAimer.TargetLocked;
        }
        else
        {
            turretAimer.ClearAimPoint();
        }

        fireBattery.Tick(targetAcquired, turret.turretStats.GetStatOfType(TurretStatType.Precision).GetCurrentValue(), turret.turretStats.GetStatOfType(TurretStatType.MaxDeviationAngle).GetCurrentValue());
    }

    public void SetTurretRotators(List<TurretRotator> rotators)
    {
        turretAimer.SetRotators(rotators);
    }

    public void SetWeaponBuiltModule(WeaponBuiltModule weaponBuiltModule)
    {
        this.weaponBuiltModule = weaponBuiltModule;

        turretAimer.SetAimOrigin(weaponBuiltModule.GetAimOrigin());

        this.weaponBuiltModule.Initialize(turret);

        if (fireBattery != null)
            this.fireBattery.Initialize(this.weaponBuiltModule);
    }

    public void SetFireBattery(FireBattery fireBattery)
    {
        this.fireBattery = fireBattery;

        if(weaponBuiltModule != null)
            this.fireBattery.Initialize(weaponBuiltModule);

    }

    public void ResetModules()
    {
        combatActive = false;
        if (weaponBuiltModule != null)
        {
            turret.UnregisterWeapon(weaponBuiltModule);
            weaponBuiltModule.DetachFromTurret();
        }
        if (fireBattery != null) fireBattery.Initialize(null);
        weaponBuiltModule = null;
        fireBattery = null;
        turretAimer.ClearAimPoint();
        turretAimer.SetAimOrigin(null);
        turretAimer.SetRotators(new List<TurretRotator>());
    }

    public void OnDrawGizmos()
    {
        if (turret == null)
            return;

        // Alcance
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(turret.transform.position, turret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentValue());

        float halfAngle = turret.turretStats.GetStatOfType(TurretStatType.RotationAngle).GetCurrentValue() * 0.5f;

        Vector3 origin = turret.transform.position;
        Vector3 forward = turret.transform.forward;

        // Forward de referencia
        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + forward * turret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentValue());

        // Límites izquierdo y derecho
        Vector3 leftLimit = Quaternion.AngleAxis(-halfAngle, Vector3.up) * forward;
        Vector3 rightLimit = Quaternion.AngleAxis(halfAngle, Vector3.up) * forward;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, origin + leftLimit * turret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentValue());
        Gizmos.DrawLine(origin, origin + rightLimit * turret.turretStats.GetStatOfType(TurretStatType.Range).GetCurrentValue());
    }
}
