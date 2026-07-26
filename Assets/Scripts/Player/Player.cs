using System.Threading.Tasks;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour, IWorldInitializable
{
    private PlayerController playerController;

    public PlayerController PlayerController => playerController;

    [Header("Player Movement")]

    [SerializeField]
    private PlayerMovementConfig playerMovementConfig;

    [SerializeField]
    private PlayerLookConfig playerLookConfig;

    public Task InitializeWorld()
    {
        CharacterController characterController = GetComponent<CharacterController>();
        playerController = new PlayerController(this, characterController, playerMovementConfig, playerLookConfig);

        playerController.BindInputs();

        return Task.CompletedTask;
    }

    private void Update()
    {
        playerController?.Update(Time.deltaTime);
    }

    private void OnEnable()
    {
        playerController?.Enable();
    }

    private void OnDisable()
    {
        playerController?.Disable();
    }
}
