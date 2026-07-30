using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuyModuleButton : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI nameText;

    [SerializeField]
    private TextMeshProUGUI priceText;

    [SerializeField]
    private ModuleDefinition module;

    public event Action<ModuleDefinition> OnClickBuyModule;

    private Button button;

    private void Awake()
    {
        nameText.text = module.moduleName;
        priceText.text = module.price.ToString();

        button = GetComponent<Button>();
        button.onClick.AddListener(ClickBuyModule);
    }

    private void ClickBuyModule()
    {
        OnClickBuyModule.Invoke(module);
    }
}
