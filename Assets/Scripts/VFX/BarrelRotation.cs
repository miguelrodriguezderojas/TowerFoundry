using UnityEngine;

public class BarrelRotation : MonoBehaviour
{
    [SerializeField]
    private BarrelTurretModule barrelModule;

    [SerializeField]
    private Transform rotatoryBarrel;

    [SerializeField]
    private int BarrelCount = 6;

    private float degreesPerSecond;

    private void Awake()
    {
        barrelModule.OnShotsPerMinuteUpdated += HandleShotsPerMinuteUpdated;
    }

    private void HandleShotsPerMinuteUpdated(float shotsPerMinute)
    {
        float shotsPerSecond = shotsPerMinute / 60f;
        float rotationPerShot = 360f / BarrelCount;

        degreesPerSecond = shotsPerSecond * rotationPerShot;
    }

    private void Update()
    {
        if (barrelModule.CurrentTurret == null)
            return;

        if (!barrelModule.CurrentTurret.InCombat)
            return;

        rotatoryBarrel.Rotate(
            Vector3.forward,
            degreesPerSecond * Time.deltaTime,
            Space.Self
        );
    }
}
