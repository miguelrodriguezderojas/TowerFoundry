using TMPro;
using UnityEngine;

public class EconomyUI : CoordinatedUI
{
    [SerializeField]
    private TextMeshProUGUI globalBalanceText;

    [SerializeField]
    private TextMeshProUGUI inventoryBalanceText;

    [SerializeField]
    private GameObject parent;

    protected override GameObject UIRoot => parent;

    protected override bool IsHUD => true;

    private void Start()
    {
        PlayerEconomy.Instance.OnAvailableBalanceChanged += LoadBalance;

        LoadBalance(0);
    }

    private void LoadBalance(int i)
    {
        globalBalanceText.text = PlayerEconomy.Instance.GlobalBalance.ToString();

        inventoryBalanceText.text = PlayerEconomy.Instance.InventoryBalance.ToString();
    }
}
