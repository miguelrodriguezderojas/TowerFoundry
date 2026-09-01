using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Max Deviation", fileName = "MaxDeviation")]
public class MaxDeviationAngleEffect : ModuleEffect
{
    [SerializeField]
    private int amount;

    public override void Apply(Turret turret)
    {
        turret.turretStats.MaxDeviationAngle.flatValue += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.turretStats.MaxDeviationAngle.previewFlatValue += amount;
    }
}
