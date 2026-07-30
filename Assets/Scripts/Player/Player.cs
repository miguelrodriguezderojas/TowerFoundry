using System.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour, IWorldInitializable
{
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

    public Task InitializeWorld()
    {
        CharacterController characterController = GetComponent<CharacterController>();
        playerController = new PlayerController(this, characterController, playerMovementConfig, playerLookConfig);

        Camera playerCamera = Camera.main;
        playerInteraction = new PlayerInteraction(this, playerCamera, interactionDistance, interactionMask);

        heldController = new PlayerHeldController(this, holdParent, dropOrigin);

        return Task.CompletedTask;
    }

    private void Update()
    {
        playerController?.Tick(Time.deltaTime);
        playerInteraction?.Tick();
    }

    public void OpenUI()
    {
        playerController?.LockMovement(true);
        playerInteraction?.LockInteraction(true);
        heldController?.LockInteraction(true);
    }

    public void CloseUI()
    {
        playerController?.LockMovement(false);
        playerInteraction?.LockInteraction(false);
        heldController?.LockInteraction(false);
    }
}
