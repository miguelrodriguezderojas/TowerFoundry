using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

public class TutorialUI : CoordinatedUI, IGameSystem
{
    [SerializeField] private GameObject tutorialRoot;
    [SerializeField] private GameObject[] pages;
    [SerializeField] private UnityEngine.UI.Button previousButton;
    [SerializeField] private UnityEngine.UI.Button nextButton;
    [SerializeField] private UnityEngine.UI.Button skipButton;

    private int currentPage;

    protected override GameObject UIRoot => tutorialRoot;
    protected override bool ClosesOtherInterfaces => true;

    protected override void Awake()
    {
        base.Awake();
        TryCloseUI();
    }

    public Task Initialize() => Task.CompletedTask;
    public Task InitializeWorld() => Task.CompletedTask;

    public Task StartGame()
    {
        if (pages != null && pages.Length > 0)
        {
            ShowPage(0);
            Player.Instance.OpenUI(this);
        }

        return Task.CompletedTask;
    }

    public void ShowPreviousPage()
    {
        if (currentPage > 0) ShowPage(currentPage - 1);
    }

    public void ShowNextPage()
    {
        if (pages != null && currentPage < pages.Length - 1) ShowPage(currentPage + 1);
    }

    public void SkipTutorial()
    {
        if (Player.Instance != null && Player.Instance.GetCurrentUI() == this)
            Player.Instance.TryCloseCurrentUI();
        else
            TryCloseUI();
    }

    private void ShowPage(int index)
    {
        currentPage = index;
        for (int i = 0; i < pages.Length; i++)
            if (pages[i] != null) pages[i].SetActive(i == currentPage);

        previousButton.gameObject.SetActive(currentPage > 0);
        nextButton.gameObject.SetActive(currentPage < pages.Length - 1);
        skipButton.gameObject.SetActive(true);
        SelectNavigationButton();
    }

    protected override void OnVisibilityChanged(bool visible)
    {
        if (EventSystem.current == null || tutorialRoot == null) return;

        if (visible)
            SelectNavigationButton();
        else if (EventSystem.current.currentSelectedGameObject != null
            && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(tutorialRoot.transform))
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void SelectNavigationButton()
    {
        if (EventSystem.current == null || tutorialRoot == null || !tutorialRoot.activeInHierarchy) return;

        var button = nextButton != null && nextButton.gameObject.activeInHierarchy ? nextButton : skipButton;
        if (button != null) EventSystem.current.SetSelectedGameObject(button.gameObject);
    }
}
