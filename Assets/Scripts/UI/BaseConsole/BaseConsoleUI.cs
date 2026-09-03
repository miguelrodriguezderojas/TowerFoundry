using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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

    public Task InitializeWorld()
    {
        TryCloseUI();

        closeButton.onClick.AddListener(HandleCloseButton);

        HordeManager.Instance.OnNewHorde += LoadHordeData;

        return Task.CompletedTask;
    }

    public void LoadHordeData(HordeDefinition hordeDefinition)
    {
        List<EntryData> entryDatas = hordeDefinition.GetEntryDatas();

        foreach (EntryData entryData in entryDatas)
        {
            EntryDataUI entryDataUI = entryDatasUI.FirstOrDefault(x => x.GetSpawnDirection() == entryData.direction);

            if (entryDataUI == null)
                return;

            entryDataUI.LoadEntryData(entryData);
        }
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
}
