using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum BaseConsoleState { WavePreparation, WaveActive, RewardSelection }

public class BaseConsoleUI : CoordinatedUI, IWorldInitializable
{
    [SerializeField] private GameObject parent;
    protected override GameObject UIRoot => parent;
    protected override bool ClosesOtherInterfaces => true;
    [SerializeField] public Button closeButton;
    [SerializeField] private Button backdropCloseButton;
    [SerializeField] private List<EntryDataUI> entryDatasUI;
    [SerializeField] private Button startButton;
    [SerializeField] private TextMeshProUGUI startButtonText;
    [SerializeField] private TextMeshProUGUI currentRound;
    [Header("Wave rewards")]
    [SerializeField] private GameObject normalPanel;
    [SerializeField] private GameObject previewPanel;
    [SerializeField] private GameObject rewardSelectionPanel;
    [SerializeField] private TMP_Text rewardStatus;
    [SerializeField] private RewardPreviewUI[] rewardPreviews;
    [SerializeField] private RewardCardUI[] rewardCards;
    private HordeManager hordeManager;
    private RoundRewardManager rewards;
    private bool initialized;
    public BaseConsoleState State { get; private set; }

    public Task InitializeWorld()
    {
        if (initialized) return Task.CompletedTask;
        TryCloseUI();
        hordeManager = HordeManager.Instance;
        rewards = hordeManager.Rewards;
        closeButton.onClick.AddListener(HandleCloseButton);
        if (backdropCloseButton != null) 
            backdropCloseButton.onClick.AddListener(HandleCloseButton);
        startButton.onClick.AddListener(HandleStartButtonClick);

        hordeManager.OnNewHorde += HandleNewHorde;
        hordeManager.OnHordeEnd += RefreshState;
        hordeManager.OnHordeStart += RefreshState;
        hordeManager.OnCampaignCompleted += RefreshState;
        rewards.OnStateChanged += RefreshState;
        initialized = true;
        if (hordeManager.CurrentHorde != null) 
            LoadHordeData(hordeManager.CurrentHorde, hordeManager.CurrentHordeIndex);
        RefreshState();
        return Task.CompletedTask;
    }

    public override bool TryOpenUI()
    {
        RefreshState();
        return base.TryOpenUI();
    }

    private void LoadHordeData(HordeDefinition definition, int index)
    {
        foreach (var data in definition.GetEntryDatas())
        {
            var entry = entryDatasUI.FirstOrDefault(x => x.GetSpawnDirection() == data.direction);
            if (entry != null) 
                entry.LoadEntryData(data);
        }
        currentRound.text = (index + 1).ToString();
    }

    private void HandleNewHorde(HordeDefinition definition, int index)
    {
        LoadHordeData(definition, index);
        RefreshState();
    }

    private void RefreshState()
    {
        if (!initialized) return;
        State = rewards.HasPendingReward ? BaseConsoleState.RewardSelection :
            hordeManager.IsWaveActive ? BaseConsoleState.WaveActive : BaseConsoleState.WavePreparation;

        bool selecting = State == BaseConsoleState.RewardSelection;

        normalPanel.SetActive(!selecting);
        rewardSelectionPanel.SetActive(selecting);
        previewPanel.SetActive(!selecting && rewards.CurrentRewards.Count > 0);
        startButton.interactable = State == BaseConsoleState.WavePreparation && hordeManager.CanStartHorde;
        startButtonText.text = State == BaseConsoleState.WaveActive ? "HORDE IN PROGRESS" :
            hordeManager.CurrentHorde == null ? "ALL WAVES COMPLETED" : "INITIATE HORDE";
        if (hordeManager.CurrentHorde == null) currentRound.text = "—";
        rewardStatus.text = "Elige una recompensa. Las otras dos se descartarán.";
        for (int i = 0; i < rewardPreviews.Length; i++)
        {
            var reward = i < rewards.CurrentRewards.Count ? rewards.CurrentRewards[i] : null;

            rewardPreviews[i].Setup(reward);
            rewardPreviews[i].gameObject.SetActive(reward != null);
        }
        for (int i = 0; i < rewardCards.Length; i++)
        {
            var reward = selecting && i < rewards.CurrentRewards.Count ? rewards.CurrentRewards[i] : null;
            rewardCards[i].Setup(reward, SelectReward);
            rewardCards[i].SetInteractable(!rewards.IsProcessing);
        }
    }

    private void SelectReward(string id)
    {
        foreach (var card in rewardCards) 
            card.SetInteractable(false);

        if (!rewards.SelectReward(id))
        {
            RefreshState();
            rewardStatus.text = "No se pudo entregar la recompensa. Tus opciones se conservan; inténtalo de nuevo.";
        }

        Player.Instance.CloseUI();
    }
    private void HandleCloseButton()
    {
        if (Player.Instance != null) Player.Instance.CloseUI();
        else TryCloseUI();
    }
    private void HandleStartButtonClick()
    {
        if (hordeManager.TryStartHorde()) HandleCloseButton();
    }
    protected override void OnDestroy()
    {
        if (closeButton != null) closeButton.onClick.RemoveListener(HandleCloseButton);
        if (backdropCloseButton != null) backdropCloseButton.onClick.RemoveListener(HandleCloseButton);
        if (startButton != null) startButton.onClick.RemoveListener(HandleStartButtonClick);
        if (hordeManager != null)
        {
            hordeManager.OnNewHorde -= HandleNewHorde;
            hordeManager.OnHordeEnd -= RefreshState;
            hordeManager.OnHordeStart -= RefreshState;
            hordeManager.OnCampaignCompleted -= RefreshState;
        }
        if (rewards != null) rewards.OnStateChanged -= RefreshState;
        base.OnDestroy();
    }
}
