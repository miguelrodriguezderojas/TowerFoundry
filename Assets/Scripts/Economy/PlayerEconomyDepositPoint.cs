using System;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// Physical transfer endpoint backed directly by the player's global balance.
/// It never owns a separate currency amount.
/// </summary>
public sealed class PlayerEconomyDepositPoint : MonoBehaviour, IScrewStorage
{
    public int CurrentAmount => PlayerEconomy.Instance.GlobalBalance;

    public event Action OnAmountChanged;

    private void Start()
    {
        PlayerEconomy.Instance.OnGlobalBalanceChanged += HandleBalanceChanged;
    }

    public void Add(int amount)
    {
        PlayerEconomy.Instance.Add(amount);
    }

    public int Remove(int amount)
    {
        if (amount <= 0)
            return 0;

        int removed = Mathf.Min(amount, PlayerEconomy.Instance.GlobalBalance);
        return PlayerEconomy.Instance.TrySpend(removed) ? removed : 0;
    }

    public bool CanAfford(int amount)
    {
        return amount >= 0 && PlayerEconomy.Instance.GlobalBalance >= amount;
    }

    private void HandleBalanceChanged(int _)
    {
        OnAmountChanged?.Invoke();
    }
}
