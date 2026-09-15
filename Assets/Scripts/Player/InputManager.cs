using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class InputManager : MonoBehaviour, IGameSystem
{
    public static InputManager Instance { get; private set; }

    public InputSystem_Actions Actions { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Actions != null)
        {
            Actions.Disable();
            Actions.Dispose();
            Actions = null;
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }

    Task IGameSystem.Initialize()
    {
        Actions = new InputSystem_Actions();
        Actions.Enable();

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
}