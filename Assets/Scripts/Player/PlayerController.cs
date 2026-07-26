using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.LowLevel;

public class PlayerController : MonoBehaviour
{
    [HideInInspector]
    public Player player;

    private CharacterController characterController;

    private PlayerMovement playerMovement;

    private PlayerLook playerLook;

    [SerializeField]
    private PlayerMovementConfig playerMovementConfig;

    [SerializeField]
    private PlayerLookConfig playerLookConfig;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        playerMovement = new PlayerMovement(characterController, transform, playerMovementConfig);
        playerLook = new PlayerLook(transform, Camera.main.transform, playerLookConfig);
    }

    private void OnEnable()
    {
        SetCursor(true);

        InputManager.Instance.Actions.Player.Move.performed += OnMove;
        InputManager.Instance.Actions.Player.Move.canceled += OnMove;

        InputManager.Instance.Actions.Player.Sprint.performed += OnSprint;
        InputManager.Instance.Actions.Player.Sprint.canceled += OnSprint;

        InputManager.Instance.Actions.Player.Jump.performed += OnJump;

        InputManager.Instance.Actions.Player.Look.performed += OnLook;
        InputManager.Instance.Actions.Player.Look.canceled += OnLook;
    }

    private void OnDisable()
    {
        SetCursor(false);
    }

    private void Update()
    {
        playerMovement.Tick(Time.deltaTime);
        playerLook.Tick(Time.deltaTime);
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
        playerLook.SetLookInput(ctx.ReadValue<Vector2>());
    }

    private void SetCursor(bool locked)
    {
        Cursor.lockState =
            locked
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !locked;
    }
}