using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField]
    public Anchorage foundationAnchorage;

    [SerializeField]
    public TurretDefinition turretDefinition;

    public TurretStats turretStats;

    private TurretCombat turretCombat;

    private TurretBuilder turretBuilder;

    public event Action OnTurretUpdated;

    private void Awake()
    {
        turretCombat = new TurretCombat(this);
        turretBuilder = new TurretBuilder(this);
        turretStats = new TurretStats();
    }

    private void Update()
    {
        turretCombat.Tick();
    }

    private void ApplyModuleEffects(BuiltModule builtModule)
    {
        foreach (ModuleEffect effect in builtModule.GetModuleDefinition().effects)
        {
            effect.Apply(this);
        }
    }

    public void PreviewApplyModuleEffects(BuiltModule builtModule)
    {
        foreach (ModuleEffect effect in builtModule.GetModuleDefinition().effects)
        {
            effect.PreviewApply(this);
        }
        OnTurretUpdated?.Invoke();
    }

    public void ClearPreviewModuleEffects()
    {
        turretStats.ResetPreviews();

        OnTurretUpdated?.Invoke();
    }

    private bool IsTurretCompleted()
    {
        if (!HasEnoughPower())
            return false;

        if (!turretBuilder.HasAllRequiredModules())
            return false;

        return true;
    }

    private bool HasEnoughPower()
    {
        return turretStats.PowerConsumption.GetCurrentValue() <= turretStats.PowerGeneration.GetCurrentValue();
    }

    public bool IsTowerActive()
    {
        return turretCombat.combatActive;
    }

    public void RotateTurretAngle(int angle)
    {
        transform.Rotate(0f, angle, 0f, Space.Self);
    }

    public bool TryBuildModule(ModuleDefinition module)
    {
        if (turretBuilder.AcceptsModule(module.builtPrefab))
        {
            BuiltModule builtModule = Instantiate(module.builtPrefab);

            turretBuilder.PlaceModule(builtModule);

            builtModule.InitializeTurret(this);

            ApplyModuleEffects(builtModule);
            ClearPreviewModuleEffects();

            if (!turretCombat.combatActive)
                turretCombat.combatActive = IsTurretCompleted();

            OnTurretUpdated?.Invoke();

            return true;
        }

        return false;
    }

    public PreviewData GetPreviewData(ModuleDefinition moduleDefinition)
    {
        return turretBuilder.GetPreviewData(moduleDefinition);
    }

    public void SetTurretRotators(List<TurretRotator> rotators)
    {
        turretCombat.SetTurretRotators(rotators);
    }

    public void SetWeaponModule(WeaponBuiltModule weaponBuiltModule)
    {
        turretCombat.SetWeaponBuiltModule(weaponBuiltModule);
    }

    public void SetFireBattery(FireBattery fireBattery)
    {
        turretCombat.SetFireBattery(fireBattery);
    }

    private void OnDrawGizmos()
    {
        if(turretCombat != null)
            turretCombat.OnDrawGizmos();
    }
}
