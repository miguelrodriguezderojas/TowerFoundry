using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Power Consumption", fileName = "PowerConsumption")]
public class PowerConsumption : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.stats.PowerConsumption.flatValue += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.stats.PowerConsumption.previewFlatValue += amount;
    }

    public int GetPowerConsumption()
    {
        return amount;
    }
}