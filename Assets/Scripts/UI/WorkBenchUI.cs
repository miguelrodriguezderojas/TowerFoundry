using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorkBenchUI : MonoBehaviour, IInterface, IWorldInitializable
{
    [SerializeField]
    private GameObject layout;

    [SerializeField]
    public Button closeButton;

    [SerializeField] private Button backdropCloseButton;

    [SerializeField]
    public List<ModuleCard> moduleCards;

    [SerializeField]
    private TextMeshProUGUI currentBalance;

    [SerializeField] private TechTreeUI techTreeUI;
    private bool initialized;
    private int balance;
    public event Action<TechTreeItemDefinition> OnModuleCardClicked;

    public Task InitializeWorld()
    {
        TryCloseUI();

        if (techTreeUI != null) techTreeUI.Rebuild();
        ReplaceModuleCards(new List<ModuleCard>(moduleCards));

        closeButton.onClick.AddListener(HandleCloseButton);
        if (backdropCloseButton != null)
            backdropCloseButton.onClick.AddListener(HandleCloseButton);

        InitializeModuleCards();

        TechTreeManager.Instance.OnItemStateChanged += HandleItemChangeState;
        initialized = true;

        return Task.CompletedTask;
    }

    public bool TryOpenUI()
    {
        layout.SetActive(true);

        return true;
    }

    public void TryCloseUI()
    {
        layout.SetActive(false);
    }

    private void HandleCloseButton()
    {
        Player.Instance.CloseUI();
    }

    private void InitializeModuleCards()
    {
        if (techTreeUI != null && techTreeUI.LastError != null) return;
        foreach(ModuleCard card in moduleCards)
        {
            TechTreeItemState state = TechTreeManager.Instance.GetItemState(card.moduleTechTreeDefinition);

            switch (state)
            {
                case TechTreeItemState.Unlocked:
                    card.SetUnlockedCard();
                    break;

                case TechTreeItemState.Available:
                    card.SetAvailableCard();
                    break;

                case TechTreeItemState.Locked:
                    card.SetLockedCard();
                    break;
            }
        }
        if (techTreeUI != null) techTreeUI.RefreshConnections();
    }

    // A single stable event lets WorkBench subscribe before runtime cards have been generated.
    public void ReplaceModuleCards(List<ModuleCard> cards)
    {
        foreach (var card in moduleCards)
            if (card != null) card.OnClickModuleCard -= ForwardModuleClick;
        moduleCards = cards;
        foreach (var card in moduleCards)
        {
            card.OnClickModuleCard += ForwardModuleClick;
            card.SetBalance(balance);
        }
        if (initialized) InitializeModuleCards();
    }

    private void ForwardModuleClick(TechTreeItemDefinition item) => OnModuleCardClicked?.Invoke(item);

    private void HandleItemChangeState(TechTreeItemDefinition item)
    {
        // Unlocking also changes the availability of dependent modules.
        InitializeModuleCards();
    }

    public void SetCurrentBalanceUI(int balance)
    {
        this.balance = balance;
        currentBalance.text = balance.ToString();
        foreach (ModuleCard card in moduleCards)
            card.SetBalance(balance);
    }

    private void OnDestroy()
    {
        foreach (var card in moduleCards)
            if (card != null) card.OnClickModuleCard -= ForwardModuleClick;
        if (TechTreeManager.Instance != null)
            TechTreeManager.Instance.OnItemStateChanged -= HandleItemChangeState;
        if (closeButton != null)
            closeButton.onClick.RemoveListener(HandleCloseButton);
        if (backdropCloseButton != null)
            backdropCloseButton.onClick.RemoveListener(HandleCloseButton);
    }
}
