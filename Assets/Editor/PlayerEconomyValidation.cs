using System;
using UnityEditor;
using UnityEngine;

public static class PlayerEconomyValidation
{
    private sealed class PortableContainer : IPlayerCurrencyContainer
    {
        public int CurrentAmount { get; private set; }
        public event Action OnCurrencyChanged;

        public PortableContainer(int amount) => CurrentAmount = amount;

        public void Add(int amount)
        {
            if (amount <= 0) return;
            CurrentAmount += amount;
            OnCurrencyChanged?.Invoke();
        }

        public int Remove(int amount)
        {
            if (amount <= 0) return 0;
            int removed = Mathf.Min(amount, CurrentAmount);
            CurrentAmount -= removed;
            OnCurrencyChanged?.Invoke();
            return removed;
        }

        public bool CanAfford(int amount) => amount >= 0 && CurrentAmount >= amount;
    }

    [MenuItem("Tools/Tower Foundry/Validate player economy")]
    public static void Run()
    {
        GameObject host = new("Player economy validation");
        try
        {
            PlayerEconomy economy = host.AddComponent<PlayerEconomy>();
            PlayerEconomyDepositPoint deposit = host.AddComponent<PlayerEconomyDepositPoint>();
            ScrewStorage turretStorage = host.AddComponent<ScrewStorage>();
            PortableContainer tool = new(50);

            economy.Add(100);
            economy.RegisterOwnedContainer(tool);
            Check(economy.GlobalBalance == 100 && economy.AvailableBalance == 150, "Available balance did not include the owned container.");
            Check(economy.TrySpend(120), "A purchase covered by global and portable funds was rejected.");
            Check(economy.GlobalBalance == 0 && tool.CurrentAmount == 30, "Spending did not use global funds before portable funds.");

            economy.UnregisterOwnedContainer(tool);
            Check(economy.AvailableBalance == 0 && tool.CurrentAmount == 30, "Dropped portable funds still count as available.");

            deposit.Add(25);
            Check(economy.GlobalBalance == 25 && deposit.CurrentAmount == 25, "Deposit endpoint did not proxy the global balance.");

            turretStorage.Add(40);
            turretStorage.Remove(15);
            Check(turretStorage.CurrentAmount == 25 && economy.AvailableBalance == 25, "Local turret storage affected the player economy.");

            Debug.Log("PASS: global balance, deposit proxy, portable ownership, deterministic spending and local storage isolation.");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
