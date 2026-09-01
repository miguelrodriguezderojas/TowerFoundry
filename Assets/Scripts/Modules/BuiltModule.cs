using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class BuiltModule : MonoBehaviour
{
    [SerializeField]
    private List<Anchorage> anchorages = new List<Anchorage>();

    [SerializeField]
    private ModuleDefinition definition;

    [SerializeField]
    private Transform meshParent;

    [SerializeField]
    private ParticleSystem spawnParticles;

    public ModuleSlot GetModuleType()
    {
        return definition.slot;
    }

    public void ResetTransform()
    {
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
    }

    public abstract void InitializeTurret(Turret turret);

    public List<Anchorage> GetAnchorages()
    {
        return anchorages;
    }

    public Transform GetMeshParentTransform()
    {
        return meshParent;
    }

    public ModuleDefinition GetModuleDefinition()
    {
        return definition;
    }

    public int GetModuleWeight()
    {
        int weight = 0;

        WeightEffect weightEffect = (WeightEffect)definition.effects.Where(x => x is WeightEffect).FirstOrDefault();

        if (weightEffect != null)
            weight = weightEffect.GetWeight();


        return weight;
    }

    public int GetModulePowerConsumption()
    {
        int powerConsumption = 0;

        PowerConsumption powerConsumptionEffect = (PowerConsumption)definition.effects.FirstOrDefault(x => x is PowerConsumption);

        if (powerConsumptionEffect != null)
            powerConsumption = powerConsumptionEffect.GetPowerConsumption();

        return powerConsumption;
    }

    public void PlaySpawnParticles()
    {
        spawnParticles.Play();
    }
}
