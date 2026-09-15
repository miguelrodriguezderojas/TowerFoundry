using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResearchConsoleUI : CoordinatedUI
{
    protected override GameObject UIRoot => uiRoot;

    protected override bool ClosesOtherInterfaces => true;

    [SerializeField]
    private GameObject uiRoot;
    [SerializeField] private ResearchUnlockManager unlockManager;
    [SerializeField] private GameObject purchasePanel;
    [SerializeField] private GameObject selectionPanel;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private ResearchUnlockCard[] cards;

    [SerializeField] private Button backdropCloseButton;

    protected override void Awake()
    {
        base.Awake();
        purchaseButton.onClick.AddListener(Purchase);
        closeButton.onClick.AddListener(Close);
        if (backdropCloseButton != null)
            backdropCloseButton.onClick.AddListener(Close);
        TryCloseUI();
    }

    private void OnEnable()
    {
        if (unlockManager != null) unlockManager.OnStateChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (unlockManager != null) unlockManager.OnStateChanged -= Refresh;
    }

    public override bool TryOpenUI()
    {
        if (unlockManager == null) return false;
        unlockManager.RefreshAvailability();
        Refresh();
        return base.TryOpenUI();
    }

    private void Purchase() => unlockManager.GenerateOpportunity();
    private void Select(string id)
    {
        if (!unlockManager.SelectUnlock(id))
            statusText.text = "This technology is no longer available. Your research choices have been kept.";
    }

    private void Close()
    {
        if (Player.Instance != null) Player.Instance.CloseUI();
        else TryCloseUI();
    }

    private void Refresh()
    {
        if (unlockManager == null || purchasePanel == null) return;
        bool pending = unlockManager.HasPendingOpportunity;
        purchasePanel.SetActive(!pending);
        selectionPanel.SetActive(pending);
        priceText.text = unlockManager.FreeOpportunities > 0
            ? $"FREE RESEARCH  /  {unlockManager.FreeOpportunities} AVAILABLE"
            : $"RESEARCH COST  /  {unlockManager.ResearchPrice:N0}";
        balanceText.text = $"AVAILABLE BALANCE  /  {unlockManager.AvailableBalance:N0}";
        purchaseButton.interactable = unlockManager.CanPurchase;
        statusText.text = pending ? "Choose one technology. The other options will be discarded." :
            !unlockManager.HasAvailableUnlocks ? "No research available." :
            !unlockManager.CanPurchase ? "Insufficient funds to start research." :
            unlockManager.FreeOpportunities > 0 ? "Use one free opportunity. No coins will be charged." : "Unlock new technology.";
        for (int i = 0; i < cards.Length; i++)
        {
            bool show = pending && i < unlockManager.CurrentOptions.Count;
            cards[i].gameObject.SetActive(show);
            if (show) cards[i].Bind(unlockManager.CurrentOptions[i], Select);
        }
    }

    protected override void OnDestroy()
    {
        if (purchaseButton != null) purchaseButton.onClick.RemoveListener(Purchase);
        if (closeButton != null) closeButton.onClick.RemoveListener(Close);
        base.OnDestroy();
    }
}
