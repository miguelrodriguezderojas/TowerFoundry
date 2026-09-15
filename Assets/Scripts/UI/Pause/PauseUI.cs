using UnityEngine;
using UnityEngine.EventSystems;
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

    protected override void OnVisibilityChanged(bool visible)
    {
        if (EventSystem.current == null) return;
        if (visible && resumeButton != null)
            EventSystem.current.SetSelectedGameObject(resumeButton.gameObject);
        else if (!visible && parent != null && EventSystem.current.currentSelectedGameObject != null
            && EventSystem.current.currentSelectedGameObject.transform.IsChildOf(parent.transform))
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void HandleExitButtonClicked()
    {
        PauseManager.Instance.ExitToMenu();
    }
}
