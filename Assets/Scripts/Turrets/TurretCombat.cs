using ProjectZima.PolygonModularTurretsPack;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TurretCombat : MonoBehaviour
{
    private TurretTargetFinder targetFinder;

    public TurretTargetFinder TargetFinder => targetFinder;

    private TurretAimer turretAimer;

    public TurretAimer TurretAimer => turretAimer;

    private WeaponBuiltModule weaponBuiltModule;

    public WeaponBuiltModule WeaponBuiltModule => weaponBuiltModule;

    private FireBattery fireBattery;

    public FireBattery FireBattery => fireBattery;

    public bool combatActive = false;

    [SerializeField]
    private Turret turret;

    private void Awake()
    {
        targetFinder = new TurretTargetFinder(TargetFinderMode.ClosestEnemy, transform);
        turretAimer = new TurretAimer();
    }

    private void Update()
    {
        if (!combatActive)
            return;

        Enemy target = targetFinder.AcquireNewTarget(turret.stats.Range, turret.stats.RotationAngle);

        bool targetAcquired = false;

        if (target != null)
        {
            Vector3 aimPoint = target.GetInterceptPosition(weaponBuiltModule.GetAimOrigin().position, weaponBuiltModule.projectileDefinition.speed, weaponBuiltModule.aimFloor);

            turretAimer.SetAimPoint(aimPoint, turret.stats.RotationSpeed);
            turretAimer.Tick();

            targetAcquired = turretAimer.TargetLocked;
        }
        else
        {
            turretAimer.ClearAimPoint();
        }

        fireBattery.Tick(targetAcquired);
    }

    public void SetTurretRotators(List<TurretRotator> rotators)
    {
        turretAimer.SetRotators(rotators);
    }

    public void SetMuzzleOrigin(Transform muzzleOrigin)
    {
        turretAimer.SetAimOrigin(muzzleOrigin);
    }

    public void SetWeaponBuiltModule(WeaponBuiltModule weaponBuiltModule)
    {
        this.weaponBuiltModule = weaponBuiltModule;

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

    private void OnDrawGizmos()
    {
        if (turret == null)
            return;

        // Alcance
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, turret.stats.Range);

        float halfAngle = turret.stats.RotationAngle * 0.5f;

        Vector3 origin = transform.position;
        Vector3 forward = transform.forward;

        // Forward de referencia
        Gizmos.color = Color.green;
        Gizmos.DrawLine(origin, origin + forward * turret.stats.Range);

        // Límites izquierdo y derecho
        Vector3 leftLimit = Quaternion.AngleAxis(-halfAngle, Vector3.up) * forward;
        Vector3 rightLimit = Quaternion.AngleAxis(halfAngle, Vector3.up) * forward;

        Gizmos.color = Color.red;
        Gizmos.DrawLine(origin, origin + leftLimit * turret.stats.Range);
        Gizmos.DrawLine(origin, origin + rightLimit * turret.stats.Range);
    }
}
