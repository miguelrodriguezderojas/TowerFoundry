using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Power Generation", fileName = "PowerGeneration")]
public class PowerGeneration : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.turretStats.PowerGeneration.flatValue += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.turretStats.PowerGeneration.previewFlatValue += amount;
    }
}
