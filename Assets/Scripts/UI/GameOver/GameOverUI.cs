using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : CoordinatedUI
{
    [SerializeField]
    private GameObject parent;

    protected override GameObject UIRoot => parent;

    protected override bool ClosesOtherInterfaces => true;

    [SerializeField]
    private Button exitButton;

    protected override void Awake()
    {
        base.Awake();
        exitButton.onClick.AddListener(HandleExitButtonClicked);
        TryCloseUI();
    }

    private void HandleExitButtonClicked()
    {
        PauseManager.Instance.ExitToMenu();
    }
}
