using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class PauseUI : CoordinatedUI
{
    [SerializeField]
    private Button resumeButton;

    [SerializeField]
    private Button exitButton;

    [SerializeField]
    private GameObject parent;

    protected override GameObject UIRoot => parent;

    protected override bool ClosesOtherInterfaces => true;

    protected override void Awake()
    {
        base.Awake();
        resumeButton.onClick.AddListener(HandleResumeButtonClicked);
        exitButton.onClick.AddListener(HandleExitButtonClicked);
        TryCloseUI();
    }

    private void HandleResumeButtonClicked()
    {
        PauseManager.Instance.ResumeGame();
    }

    private void HandleExitButtonClicked()
    {
        PauseManager.Instance.ExitToMenu();
    }
}
