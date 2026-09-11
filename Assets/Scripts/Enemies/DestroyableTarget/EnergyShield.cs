using UnityEngine;

public class EnergyShield : DestroyableTarget
{
    [SerializeField]
    private GameObject energyShield;

    public override void Destroy()
    {
        energyShield.SetActive(false);
    }

    public override void Repair()
    {
        energyShield.SetActive(true);
    }
}
