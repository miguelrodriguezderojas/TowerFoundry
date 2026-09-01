using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Precision", fileName = "Precision")]
public class PrecisionEffect : ModuleEffect
{
    [SerializeField]
    private int amount;

    public override void Apply(Turret turret)
    {
        turret.turretStats.Precision.flatValue += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.turretStats.Precision.previewFlatValue += amount;
    }
}
