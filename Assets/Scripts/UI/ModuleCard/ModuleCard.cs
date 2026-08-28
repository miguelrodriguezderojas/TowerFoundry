using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModuleCard : MonoBehaviour
{
    [SerializeField]
    public TechTreeItemDefinition moduleTechTreeDefinition;

    [SerializeField]
    private Image moduleIcon;

    [SerializeField]
    private TextMeshProUGUI moduleName;

    [SerializeField]
    private TextMeshProUGUI moduleBuyPrice;

    [SerializeField]
    private TextMeshProUGUI moduleUnlockPrice;

    [SerializeField]
    private GameObject produceSection;

    [SerializeField]
    private GameObject researchSection;

    [SerializeField]
    private GameObject lockedSection;

    private Button button;

    public event Action<TechTreeItemDefinition> OnClickModuleCard;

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
        moduleIcon.sprite = moduleTechTreeDefinition.Module.moduleIcon;
        moduleName.text = moduleTechTreeDefinition.Module.moduleName;
        moduleBuyPrice.text = moduleTechTreeDefinition.Module.price.ToString();
        moduleUnlockPrice.text = moduleTechTreeDefinition.UnlockCost.ToString();
    }

    private void ClickBuyModule()
    {
        OnClickModuleCard.Invoke(moduleTechTreeDefinition);
    }

    public void SetUnlockedCard()
    {
        produceSection.SetActive(true);
        researchSection.SetActive(false);
        lockedSection.SetActive(false);
    }

    public void SetAvailableCard()
    {
        produceSection.SetActive(false);
        researchSection.SetActive(true);
        lockedSection.SetActive(false);
    }  

    public void SetLockedCard()
    {
        produceSection.SetActive(false);
        researchSection.SetActive(false);
        lockedSection.SetActive(true);
    }
}
