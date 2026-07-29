using System;
using UnityEngine;

public class ScrewStorage : MonoBehaviour, IScrewStorage
{
    [SerializeField]
    private int capacity = 500;

    [SerializeField]
    private int currentAmount = 0;

    public int CurrentAmount => currentAmount;

    public int Capacity => capacity;

    public event Action OnAmountChanged;

    public int Add(int amount)
    {
        int freeSpace = capacity - currentAmount;

        int added = Mathf.Min(amount, freeSpace);

        currentAmount += added;

        OnAmountChanged?.Invoke();

        return added;
    }

    public int Remove(int amount)
    {
        int removed = Mathf.Min(amount, currentAmount);

        currentAmount -= removed;

        OnAmountChanged?.Invoke();

        return removed;
    }
}