using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Range", fileName = "Range")]
public class RangeEffect : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.stats.Range += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.previewStats.Range += amount;
    }
}
