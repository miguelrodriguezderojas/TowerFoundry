using TMPro;
using UnityEngine;

public class StorageUI : MonoBehaviour
{
    [SerializeField]
    private MonoBehaviour storage;

    [SerializeField]
    private TextMeshProUGUI amountText;

    private IScrewStorage ScrewStorage => storage as IScrewStorage;

    private void Start()
    {
        LoadAmount();
    }

    private void OnEnable()
    {
        if (storage is ScrewStorage localStorage)
            localStorage.OnAmountChanged += LoadAmount;
        else if (storage is PlayerEconomyDepositPoint depositPoint)
            depositPoint.OnAmountChanged += LoadAmount;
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
        amountText.text = (ScrewStorage?.CurrentAmount ?? 0).ToString();
    }
}
