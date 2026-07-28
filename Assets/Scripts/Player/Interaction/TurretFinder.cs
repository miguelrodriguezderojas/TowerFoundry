using System;
using UnityEngine;

public class TurretFinder : MonoBehaviour
{
    public static TurretFinder Instance;

    [SerializeField]
    private LayerMask turretLayer;

    [SerializeField]
    private int detectionRange;

    private Turret currentTurret;

    public event Action<Turret> OnCurrentTurretChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        TryFindTurret();
    }

    private void TryFindTurret()
    {
        Ray ray = new(Camera.main.transform.position, Camera.main.transform.forward);

        Turret turret = null;

        if (Physics.Raycast(ray, out RaycastHit hit, detectionRange, turretLayer))
        {
            turret = hit.collider.GetComponentInParent<Turret>();
        }

        if (turret == currentTurret)
            return;

        currentTurret = turret;

        OnCurrentTurretChanged?.Invoke(currentTurret);
    }
}
