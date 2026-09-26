using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScreenshotManager : MonoBehaviour
{
    public InputSystem_Actions Actions { get; private set; }

    private void Awake()
    {
        Actions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        Actions.Player.Screenshot.performed += OnScreenshot;
        Actions.Enable();
    }

    private void OnDisable()
    {
        Actions.Player.Screenshot.performed -= OnScreenshot;
        Actions.Disable();
    }

    private void OnScreenshot(InputAction.CallbackContext context)
    {
        string fileName =
            $"Screenshot_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.png";

        string path = System.IO.Path.Combine(
            Application.persistentDataPath,
            fileName
        );

        ScreenCapture.CaptureScreenshot(path);

        Debug.Log($"Screenshot captured: {path}");
    }
}