using System;
using UnityEngine;

public class ScrewStorage : MonoBehaviour, IScrewStorage
{
    [SerializeField]
    private int currentAmount = 0;

    public int CurrentAmount => currentAmount;

    public event Action OnAmountChanged;

    public void Add(int amount)
    {
        if (amount <= 0)
            return;

        currentAmount += amount;

        OnAmountChanged?.Invoke();
    }

    public int Remove(int amount)
    {
        if (amount <= 0)
            return 0;

        int removed = Mathf.Min(amount, currentAmount);

        currentAmount -= removed;

        OnAmountChanged?.Invoke();

        return removed;
    }

    public bool CanAfford(int amount)
    {
        return currentAmount >= amount;
    }
}
