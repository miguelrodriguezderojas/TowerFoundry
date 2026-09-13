using System.Globalization;
using TMPro;
using UnityEngine;

public class StorageUI : MonoBehaviour
{
    [SerializeField]
    private MonoBehaviour storage;

    [SerializeField]
    private TextMeshProUGUI amountText;

    [SerializeField] private StorageReadoutFeedback feedback;
    private int? displayedAmount;

    private IScrewStorage ScrewStorage => storage as IScrewStorage;

    private void OnEnable()
    {
        if (storage is ScrewStorage localStorage)
            localStorage.OnAmountChanged += LoadAmount;
        else if (storage is PlayerEconomyDepositPoint depositPoint)
            depositPoint.OnAmountChanged += LoadAmount;

        displayedAmount = null;
        LoadAmount();
    }

    private void OnDisable()
    {
        if (storage is ScrewStorage localStorage)
            localStorage.OnAmountChanged -= LoadAmount;
        else if (storage is PlayerEconomyDepositPoint depositPoint)
            depositPoint.OnAmountChanged -= LoadAmount;
    }

    private void LoadAmount()
    {
        int amount = ScrewStorage?.CurrentAmount ?? 0;
        if (amountText == null) return;
        amountText.text = amount.ToString("N0", CultureInfo.InvariantCulture);
        if (displayedAmount.HasValue && displayedAmount.Value != amount && feedback != null)
            feedback.PlayUpdate();
        displayedAmount = amount;
    }
}
