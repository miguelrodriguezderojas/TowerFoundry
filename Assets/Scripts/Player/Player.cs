using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour, IWorldInitializable
{
    public static Player Instance;

    private PlayerController playerController;

    public PlayerController PlayerController => playerController;

    private PlayerInteraction playerInteraction;

    public PlayerInteraction PlayerInteraction => playerInteraction;

    private PlayerHeldController heldController;

    public PlayerHeldController HeldController => heldController;

    [Header("Player Movement")]

    [SerializeField]
    private PlayerMovementConfig playerMovementConfig;

    [SerializeField]
    private PlayerLookConfig playerLookConfig;

    [Header("Player Interaction")]

    [SerializeField]
    private float interactionDistance = 3f;

    [SerializeField]
    private LayerMask interactionMask;

    [Header("Player Hold")]

    [SerializeField]
    public Transform holdParent;

    [SerializeField]
    private Transform dropOrigin;

    private IInterface currentUI;

    private PlayerRepairer repairer;

    private void Awake()
    {
        Instance = this;
    }

    public Task InitializeWorld()
    {
        CharacterController characterController = GetComponent<CharacterController>();
        playerController = new PlayerController(this, characterController, playerMovementConfig, playerLookConfig);

        Camera playerCamera = Camera.main;
        playerInteraction = new PlayerInteraction(this, playerCamera, interactionDistance, interactionMask);

        heldController = new PlayerHeldController(this, holdParent, dropOrigin);

        repairer = new PlayerRepairer();
        repairer.BindInputs();

        return Task.CompletedTask;
    }

    

    private void Update()
    {
        playerController?.Tick(Time.deltaTime);
        playerInteraction?.Tick();
    }

    public void OpenUI(IInterface ui)
    {
        if (ui == null || !ui.TryOpenUI()) return;

        if (currentUI != null && currentUI != ui)
            currentUI.TryCloseUI();
        currentUI = ui;
        LockPlayer(true);
    }

    public bool TryCloseCurrentUI()
    {
        if (currentUI == null)
            return false;

        currentUI.TryCloseUI();
        currentUI = null;

        LockPlayer(false);

        return true;
    }

    public void CloseUI()
    {
        TryCloseCurrentUI();
    }

    private void LockPlayer(bool locked)
    {
        playerController?.LockMovement(locked);
        playerInteraction?.LockInteraction(locked);
        heldController?.LockInteraction(locked);
    }

    public void PickUpItem(Holdable holdable)
    {
        heldController.PickUpItem(holdable);
    }

    public void EquipItem(Holdable holdable)
    {
        heldController.EquipItem(holdable);
    }

    public void UnequipItem(bool drop)
    {
        heldController.DropItem(drop);
    }

    public IInterface GetCurrentUI()
    {
        return currentUI;
    }

    public float GetPlayerVerticalRotation()
    {
        return transform.eulerAngles.y;
    }
}
