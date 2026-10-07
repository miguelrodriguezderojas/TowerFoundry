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

    [Header("Terminal presentation (optional)")]
    [SerializeField] private TextMeshProUGUI statusLabel;
    [SerializeField] private Image stateIndicator;
    [SerializeField] private Color unlockedColor = new Color(0.38f, 0.88f, 0.76f);
    [SerializeField] private Color availableColor = new Color(1f, 0.72f, 0.35f);
    [SerializeField] private Color lockedColor = new Color(0.56f, 0.65f, 0.70f);

    private TechTreeItemState currentState = TechTreeItemState.Locked;
    private int currentBalance;
    private bool hasBalance;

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
        if (moduleTechTreeDefinition == null || moduleTechTreeDefinition.Module == null) return;
        moduleIcon.sprite = moduleTechTreeDefinition.Module.HoldableSprite;
        moduleName.text = moduleTechTreeDefinition.Module.HoldableName;
        moduleBuyPrice.text = moduleTechTreeDefinition.Module.price.ToString();
        // Keep legacy serialized sections hidden in existing scene cards and prefabs.
        moduleUnlockPrice.gameObject.SetActive(false);
    }

    public void Bind(TechTreeItemDefinition definition)
    {
        moduleTechTreeDefinition = definition;
        LoadContent();
    }

    private void ClickBuyModule()
    {
        if (currentState != TechTreeItemState.Unlocked) return;
        OnClickModuleCard?.Invoke(moduleTechTreeDefinition);
    }

    public void SetUnlockedCard()
    {
        produceSection.SetActive(true);
        researchSection.SetActive(false);
        lockedSection.SetActive(false);
        currentState = TechTreeItemState.Unlocked;
        RefreshPresentation();
    }

    public void SetAvailableCard()
    {
        produceSection.SetActive(false);
        researchSection.SetActive(false);
        lockedSection.SetActive(false);
        currentState = TechTreeItemState.Available;
        RefreshPresentation();
    }  

    public void SetLockedCard()
    {
        produceSection.SetActive(false);
        researchSection.SetActive(false);
        lockedSection.SetActive(true);
        currentState = TechTreeItemState.Locked;
        RefreshPresentation();
    }

    public void SetBalance(int balance)
    {
        currentBalance = balance;
        hasBalance = true;
        RefreshPresentation();
    }

    private void RefreshPresentation()
    {
        if (moduleTechTreeDefinition == null || moduleTechTreeDefinition.Module == null) return;
        if (button == null) button = GetComponent<Button>();
        int cost = moduleTechTreeDefinition.Module.price;
        bool affordable = hasBalance && currentBalance >= cost;
        button.interactable = currentState == TechTreeItemState.Unlocked && affordable;
        Color color = currentState == TechTreeItemState.Locked ? lockedColor
            : currentState == TechTreeItemState.Available ? availableColor : unlockedColor;
        if (stateIndicator != null) stateIndicator.color = color;
        if (statusLabel == null) return;
        statusLabel.color = color;
        if (currentState == TechTreeItemState.Locked)
        {
            var required = new System.Collections.Generic.List<string>();
            foreach (var prerequisite in moduleTechTreeDefinition.Prerequisites)
                if (prerequisite != null && prerequisite.Module != null &&
                    (TechTreeManager.Instance == null || TechTreeManager.Instance.GetItemState(prerequisite) != TechTreeItemState.Unlocked))
                    required.Add(prerequisite.Module.HoldableName);
            statusLabel.text = "LOCKED / Requires: " + string.Join(", ", required);
        }
        else
        {
            statusLabel.text = currentState == TechTreeItemState.Unlocked ? "UNLOCKED / Ready to fabricate" : "Unlock at Research Console";
            if (currentState == TechTreeItemState.Unlocked && hasBalance && !affordable) statusLabel.text += "\nInsufficient funds";
        }
    }
}
