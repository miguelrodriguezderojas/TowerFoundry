using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BaseConsoleUI : MonoBehaviour, IWorldInitializable, IInterface
{
    [SerializeField]
    private GameObject layout;

    [SerializeField]
    public Button closeButton;

    [SerializeField]
    private List<EntryDataUI> entryDatasUI;

    [SerializeField]
    private Button startButton;

    [SerializeField] 
    private TextMeshProUGUI startButtonText;

    [SerializeField]
    private TextMeshProUGUI currentRound;

    public Task InitializeWorld()
    {
        TryCloseUI();

        closeButton.onClick.AddListener(HandleCloseButton);

        HordeManager.Instance.OnNewHorde += HandleNewHorde;

        HordeManager.Instance.OnHordeEnd += HandleHordeEnd;

        HordeManager.Instance.OnHordeStart += HandleStartHorde;

        startButton.onClick.AddListener(HandleStartButtonClick);

        EnableStartButton();

        return Task.CompletedTask;
    }

    private void LoadHordeData(HordeDefinition hordeDefinition, int hordeIndex)
    {
        List<EntryData> entryDatas = hordeDefinition.GetEntryDatas();

        foreach (EntryData entryData in entryDatas)
        {
            EntryDataUI entryDataUI = entryDatasUI.FirstOrDefault(x => x.GetSpawnDirection() == entryData.direction);

            if (entryDataUI == null)
                return;

            entryDataUI.LoadEntryData(entryData);
        }

        currentRound.text = (hordeIndex + 1).ToString();
    }

    private void HandleNewHorde(HordeDefinition hordeDefinition, int hordeIndex)
    {
        LoadHordeData(hordeDefinition, hordeIndex);
    }

    private void HandleStartHorde()
    {
        DisableStartButton();
    }

    private void HandleHordeEnd()
    {
        EnableStartButton();
    }

    public void TryCloseUI()
    {
        layout.SetActive(false);
    }

    public bool TryOpenUI()
    {
        layout.SetActive(true);

        return true;
    }

    private void HandleCloseButton()
    {
        Player.Instance.CloseUI();
    }

    private void HandleStartButtonClick()
    {
        bool started = HordeManager.Instance.TryStartHorde();

        if (started)
            HandleCloseButton();
    }

    private void DisableStartButton()
    {
        startButton.interactable = false;

        startButtonText.text = $"Wave alrady incoming";
    }

    private void EnableStartButton()
    {
        startButton.interactable = true;

        startButtonText.text = $"Call next wave";
    }
}
