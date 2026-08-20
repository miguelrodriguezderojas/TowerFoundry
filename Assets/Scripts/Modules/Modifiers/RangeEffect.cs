using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Range", fileName = "Range")]
public class RangeEffect : ModuleEffect
{
    [SerializeField] private int flatAmount;

    [SerializeField] private float modifierAmount;

    public override void Apply(Turret turret)
    {
        turret.stats.RangeFlat += flatAmount;
        turret.stats.RangeModifier += modifierAmount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.previewStats.RangeFlat += flatAmount;
        turret.previewStats.RangeModifier += modifierAmount;
    }
}
