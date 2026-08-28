using System;
using System.Collections.Generic;
using System.Linq;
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

    [SerializeField]
    public List<ModuleCard> moduleCards;

    [SerializeField]
    private TextMeshProUGUI currentBalance;

    public Task InitializeWorld()
    {
        TryCloseUI();

        closeButton.onClick.AddListener(HandleCloseButton);

        InitializeModuleCards();

        TechTreeManager.Instance.OnItemStateChanged += HandleItemChangeState;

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
    }

    private void HandleItemChangeState(TechTreeItemDefinition item)
    {
        ModuleCard card = moduleCards.FirstOrDefault(x => x.moduleTechTreeDefinition == item);

        if (card == null)
            return;

        switch (TechTreeManager.Instance.GetItemState(item))
        {
            case TechTreeItemState.Unlocked:
                card.SetUnlockedCard();
                break;
        }
    }

    public void SetCurrentBalanceUI(int balance)
    {
        currentBalance.text = balance.ToString();
    }
}
