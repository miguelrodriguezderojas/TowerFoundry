using System.Collections.Generic;
using UnityEngine;

public class TurretStatusLight : MonoBehaviour
{
    [SerializeField]
    private Turret turret;

    [SerializeField]
    private List<MeshRenderer> meshRenderers = new List<MeshRenderer>();

    [SerializeField]
    private Material disabledMaterial;

    [SerializeField]
    private Material enabledMaterial;

    private bool enabledTurret = false;

    private void Start()
    {
        turret.OnTurretUpdated += HandleTurretStatus;
    }

    private void HandleTurretStatus()
    {
        if (enabledTurret == turret.IsTowerActive())
            return;

        enabledTurret = turret.IsTowerActive();

        if (enabledTurret)
        {
            SetMeshesMaterial(enabledMaterial);
        }
        else
        {
            SetMeshesMaterial(disabledMaterial);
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
