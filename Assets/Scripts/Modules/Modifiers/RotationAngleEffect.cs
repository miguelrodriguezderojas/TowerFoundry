using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Module Effects/Rotation Angle", fileName = "RotationAngle")]
public class RotationAngleEffect : ModuleEffect
{
    [SerializeField] private int amount;

    public override void Apply(Turret turret)
    {
        turret.stats.RotationAngle += amount;
    }

    public override void PreviewApply(Turret turret)
    {
        turret.previewStats.RotationAngle += amount;
    }
}
