using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController
{
    [HideInInspector]
    public Player player;

    private PlayerMovement playerMovement;

    private PlayerLook playerLook;

    private PlayerMovementConfig playerMovementConfig;

    private PlayerLookConfig playerLookConfig;

    private bool canMove = true;
    private bool cinematicLook;

    public PlayerController(
        Player player, 
        CharacterController characterController,
        PlayerMovementConfig movementConfig,
        PlayerLookConfig lookConfig)
    {
        this.player = player;
        playerMovementConfig = movementConfig;
        playerLookConfig = lookConfig;
        playerMovement = new PlayerMovement(characterController, player.transform, playerMovementConfig);
        playerLook = new PlayerLook(player.transform, Camera.main.transform, playerLookConfig);

        BindInputs();
    }

    private void BindInputs()
    {
        SetCursor(false);

        InputManager.Instance.Actions.Player.Move.performed += OnMove;
        InputManager.Instance.Actions.Player.Move.canceled += OnMove;

        InputManager.Instance.Actions.Player.Sprint.performed += OnSprint;
        InputManager.Instance.Actions.Player.Sprint.canceled += OnSprint;

        InputManager.Instance.Actions.Player.Jump.performed += OnJump;

        InputManager.Instance.Actions.Player.Look.performed += OnLook;
        InputManager.Instance.Actions.Player.Look.canceled += OnLook;
    }

    public void Tick(float deltaTime)
    {
        if(!canMove) 
            return;
        playerMovement.Tick(deltaTime);
        if (!cinematicLook)
            playerLook.Tick(deltaTime);
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        playerMovement.SetMoveInput(ctx.ReadValue<Vector2>());
    }

    private void OnSprint(InputAction.CallbackContext ctx)
    {
        playerMovement.SetSprintRequested(ctx.ReadValueAsButton());
    }

    private void OnJump(InputAction.CallbackContext ctx)
    {
        playerMovement.SetJumpRequest();
    }

    private void OnLook(InputAction.CallbackContext ctx)
    {
        playerLook.SetLookInput(cinematicLook ? Vector2.zero : ctx.ReadValue<Vector2>());
    }

    public void SetCinematicLook(bool active)
    {
        cinematicLook = active;
        playerLook.SetLookInput(Vector2.zero);
    }

    private void SetCursor(bool available)
    {
        Cursor.lockState = !available ? CursorLockMode.Locked : CursorLockMode.None;

        Cursor.visible = available;
    }

    public void LockMovement(bool locked)
    {
        canMove = !locked;

        SetCursor(locked);
    }
}
