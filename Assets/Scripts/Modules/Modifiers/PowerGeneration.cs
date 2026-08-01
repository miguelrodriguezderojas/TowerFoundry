using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Power Generation", fileName = "PowerGeneration")]
public class PowerGeneration : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.stats.PowerGeneration += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.previewStats.PowerGeneration += amount;
    }
}
