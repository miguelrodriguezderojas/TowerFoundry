using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModuleCard : MonoBehaviour
{
    [SerializeField]
    private ModuleDefinition moduleDefinition;

    [SerializeField]
    private Image moduleIcon;

    [SerializeField]
    private TextMeshProUGUI moduleName;

    [SerializeField]
    private TextMeshProUGUI modulePrice;

    [SerializeField]
    private GameObject produceSection;

    [SerializeField]
    private GameObject researchSection;

    private Button button;

    public event Action<ModuleDefinition> OnClickBuyModule;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ClickBuyModule);
    }

    private void Start()
    {
        LoadContent();
    }

    private void LoadContent()
    {
        moduleIcon.sprite = moduleDefinition.moduleIcon;
        moduleName.text = moduleDefinition.moduleName;
        modulePrice.text = moduleDefinition.price.ToString();
    }

    private void ClickBuyModule()
    {
        OnClickBuyModule.Invoke(moduleDefinition);
    }
}
