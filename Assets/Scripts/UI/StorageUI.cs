using TMPro;
using UnityEngine;

public class StorageUI : MonoBehaviour
{
    [SerializeField]
    private ScrewStorage storage;

    [SerializeField]
    private TextMeshProUGUI amountText;

    private void Start()
    {
        LoadAmount();
    }

    private void OnEnable()
    {
        storage.OnAmountChanged += LoadAmount;
    }

    private void OnDisable()
    {
        storage.OnAmountChanged -= LoadAmount;
    }

    private void LoadAmount()
    {
        amountText.text = storage.CurrentAmount.ToString();
    }
}
