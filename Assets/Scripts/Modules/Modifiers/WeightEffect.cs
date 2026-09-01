using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Weight", fileName = "Weight")]
public class WeightEffect : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.turretStats.CurrentWeight.flatValue += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.turretStats.CurrentWeight.previewFlatValue += amount;
    }

    public int GetWeight()
    {
        return amount;
    }
}
