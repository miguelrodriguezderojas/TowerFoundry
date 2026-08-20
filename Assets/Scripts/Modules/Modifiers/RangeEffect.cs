using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Range", fileName = "Range")]
public class RangeEffect : ModuleEffect
{
    [SerializeField] private int flatAmount;

    [SerializeField] private float modifierAmount;

    public override void Apply(Turret turret)
    {
        turret.stats.Range.flatValue += flatAmount;
        turret.stats.Range.valueModifier += modifierAmount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.stats.Range.previewFlatValue += flatAmount;
        turret.stats.Range.previewValueModifier += modifierAmount;
    }
}
