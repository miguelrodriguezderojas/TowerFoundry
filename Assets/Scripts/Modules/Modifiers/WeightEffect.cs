using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Weight", fileName = "Weight")]
public class WeightEffect : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.stats.CurrentWeight.flatValue += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.stats.CurrentWeight.previewFlatValue += amount;
    }

    public int GetWeight()
    {
        return amount;
    }
}
