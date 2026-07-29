using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance;

    private int availableScrews = 0;

    private void Awake()
    {
        Instance = this;
    }

    public void AddScrews(int amount)
    {
        availableScrews += amount;

        Debug.Log("Total screws " + availableScrews);
    }

    public void SpendScrews(int amount)
    {
        availableScrews -= amount;
    }

    public bool CandAfford(int amount)
    {
        return availableScrews >= amount;
    }
}
