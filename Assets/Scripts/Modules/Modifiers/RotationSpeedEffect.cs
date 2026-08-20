using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Rotation Speed", fileName = "RotationSpeed")]
public class RotationSpeedEffect : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.stats.RotationSpeed.flatValue += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.stats.RotationSpeed.previewFlatValue += amount;
    }
}