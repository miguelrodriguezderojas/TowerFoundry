using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class HUDHider : MonoBehaviour
{
    public InputSystem_Actions Actions { get; private set; }

    [SerializeField]
    private GameObject hudParent;

    private void Awake()
    {
        Actions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        Actions.Player.HideHUD.performed += OnHideHUD;
        Actions.Enable();
    }

    private void OnDisable()
    {
        Actions.Player.HideHUD.performed -= OnHideHUD;
        Actions.Disable();
    }

    private void OnHideHUD(InputAction.CallbackContext context)
    {
        hudParent.SetActive(!hudParent.activeSelf);
    }
}
