using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class PlayerEconomy : MonoBehaviour
{
    public static PlayerEconomy Instance { get; private set; }

    [SerializeField, Min(0)]
    private int globalBalance;

    private readonly List<IPlayerCurrencyContainer> ownedContainers = new();

    public int GlobalBalance => globalBalance;

    public int InventoryBalance
    {
        get
        {
            int total = 0;
            foreach (IPlayerCurrencyContainer container in ownedContainers)
                total += container.CurrentAmount;

            return total;
        }
    }

    public int AvailableBalance => globalBalance + InventoryBalance;

    public event Action<int> OnGlobalBalanceChanged;
    public event Action<int> OnAvailableBalanceChanged;

    private void Awake()
    {
        Instance = this;
    }

    public bool CanAfford(int amount)
    {
        return amount >= 0 && AvailableBalance >= amount;
    }

    public bool TrySpend(int amount)
    {
        if (amount < 0 || !CanAfford(amount))
            return false;
        if (amount == 0)
            return true;

        int remaining = amount;
        int fromGlobal = Mathf.Min(globalBalance, remaining);
        if (fromGlobal > 0)
        {
            globalBalance -= fromGlobal;
            remaining -= fromGlobal;
            OnGlobalBalanceChanged?.Invoke(globalBalance);
        }

        // Registration order is stable, making portable-container spending deterministic.
        foreach (IPlayerCurrencyContainer container in ownedContainers)
        {
            if (remaining == 0)
                break;
            remaining -= container.Remove(remaining);
        }

        OnAvailableBalanceChanged?.Invoke(AvailableBalance);
        return true;
    }

    public void Add(int amount)
    {
        if (amount <= 0)
            return;

        globalBalance = (int)Math.Min((long)int.MaxValue, (long)globalBalance + amount);
        OnGlobalBalanceChanged?.Invoke(globalBalance);
        OnAvailableBalanceChanged?.Invoke(AvailableBalance);
    }

    public void RegisterOwnedContainer(IPlayerCurrencyContainer container)
    {
        if (container == null || ownedContainers.Contains(container))
            return;

        ownedContainers.Add(container);
        container.OnCurrencyChanged += HandleContainerChanged;
        OnAvailableBalanceChanged?.Invoke(AvailableBalance);
    }

    public void UnregisterOwnedContainer(IPlayerCurrencyContainer container)
    {
        if (container == null || !ownedContainers.Remove(container))
            return;

        container.OnCurrencyChanged -= HandleContainerChanged;
        OnAvailableBalanceChanged?.Invoke(AvailableBalance);
    }

    private void HandleContainerChanged()
    {
        OnAvailableBalanceChanged?.Invoke(AvailableBalance);
    }
}
