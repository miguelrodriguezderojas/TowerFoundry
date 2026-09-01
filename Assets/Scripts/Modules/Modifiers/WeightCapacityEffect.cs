using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Weight Capacity", fileName = "WeightCapacity")]
public class WeightCapacityEffect : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.turretStats.MaxWeight.flatValue += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.turretStats.MaxWeight.previewFlatValue += amount;
    }
}