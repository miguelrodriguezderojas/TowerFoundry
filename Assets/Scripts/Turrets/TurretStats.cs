using UnityEngine;

public class TurretStats
{
    public TurretStat CurrentWeight = new TurretStat();

    public TurretStat MaxWeight = new TurretStat();

    public TurretStat PowerGeneration = new TurretStat();

    public TurretStat PowerConsumption = new TurretStat();

    public TurretStat Range = new TurretStat();

    public TurretStat RotationAngle = new TurretStat();

    public TurretStat RotationSpeed = new TurretStat();

    public TurretStat Precision = new TurretStat();

    public TurretStat MaxDeviationAngle = new TurretStat();

    public void ResetStats()
    {
        CurrentWeight.ResetStat();
        MaxWeight.ResetStat();
        PowerGeneration.ResetStat();
        PowerConsumption.ResetStat();
        Range.ResetStat();
        RotationAngle.ResetStat();
        RotationSpeed.ResetStat();
    }

    public void ResetPreviews()
    {
        CurrentWeight.ResetPreview();
        MaxWeight.ResetPreview();
        PowerGeneration.ResetPreview();
        PowerConsumption.ResetPreview();
        Range.ResetPreview();
        RotationAngle.ResetPreview();
        RotationSpeed.ResetPreview();
    }
}