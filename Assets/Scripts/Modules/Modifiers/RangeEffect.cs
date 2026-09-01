using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Range", fileName = "Range")]
public class RangeEffect : ModuleEffect
{
    [SerializeField] private int flatAmount;

    [SerializeField] private float modifierAmount;

    public override void Apply(Turret turret)
    {
        turret.turretStats.Range.flatValue += flatAmount;
        turret.turretStats.Range.valueModifier += modifierAmount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.turretStats.Range.previewFlatValue += flatAmount;
        turret.turretStats.Range.previewValueModifier += modifierAmount;
    }
}
