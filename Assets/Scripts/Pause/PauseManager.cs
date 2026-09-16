using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour, IGameSystem
{
    public static PauseManager Instance;

    public bool IsPaused { get; private set; }

    [SerializeField]
    private PauseUI pauseUI;

    private void Awake()
    {
        Instance = this;
    }

    public void PauseGame()
    {
        if (IsPaused)
            return;

        IsPaused = true;

        Time.timeScale = 0f;

        Player.Instance.OpenUI(pauseUI);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        if (!IsPaused)
            return;

        IsPaused = false;

        Time.timeScale = 1f;

        Player.Instance.TryCloseCurrentUI();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ExitToMenu()
    {
        // Muy importante antes de cambiar de escena.
        Time.timeScale = 1f;

        SceneManager.LoadScene(Scenes.MainMenu);
    }

    public Task Initialize()
    {
        InputManager.Instance.Actions.Player.Escape.performed += HandleEscape;

        return Task.CompletedTask;
    }

    public Task InitializeWorld()
    {
        return Task.CompletedTask;
    }

    public Task StartGame()
    {
        return Task.CompletedTask;
    }

    private void HandleEscape(InputAction.CallbackContext ctx)
    {
        // Si estamos pausados, ESC cierra el menú de pausa.
        if (IsPaused)
        {
            ResumeGame();
            return;
        }

        // Una UI normal tiene prioridad sobre el menú de pausa.

        IInterface currentUI = Player.Instance.GetCurrentUI();

        if(currentUI != null)
        {
            CoordinatedUI coordinatedUI = currentUI as CoordinatedUI;

            if(coordinatedUI != null)
            {
                if (coordinatedUI.allowsEscClose)
                {
                    Player.Instance.TryCloseCurrentUI();
                }
                return;
            }
        }

        // No había ninguna UI abierta.
        PauseGame();
    }

}
