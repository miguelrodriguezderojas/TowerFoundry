using System.Collections.Generic;
using UnityEngine;

public class TurretStatusLight : MonoBehaviour
{
    [SerializeField]
    private Turret turret;

    [SerializeField]
    private List<MeshRenderer> meshRenderers = new List<MeshRenderer>();

    [SerializeField]
    private Material blockedMaterial;

    [SerializeField]
    private Material availableMaterial;

    [SerializeField]
    private Material activeMaterial;

    private void Start()
    {
        turret.OnTurretUpdated += HandleTurretStatus;

        HandleTurretStatus();
    }

    private void HandleTurretStatus()
    {
        TurretStatus turretStatus = turret.GetTurretStatus();

        switch (turretStatus)
        {
            case TurretStatus.Blocked:
                SetMeshesMaterial(blockedMaterial);
                break;

            case TurretStatus.Available:
                SetMeshesMaterial(availableMaterial);
                break;

            case TurretStatus.Active:
                SetMeshesMaterial(activeMaterial);
                break;
        }
    }

    private void SetMeshesMaterial(Material material)
    {
        foreach(MeshRenderer mr in meshRenderers)
        {
            mr.material = material;
        }
    }
}
