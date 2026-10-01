using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class CinemachineController : MonoBehaviour
{
    [SerializeField] private CinemachineBrain cinemachineBrain;
    [SerializeField] private CinemachineCamera teaserCamera;

    private bool usingCinemachine;
    private Camera gameplayCamera;
    private Player gameplayPlayer;
    private PlayerController suspendedController;
    private Vector3 gameplayLocalPosition;
    private Quaternion gameplayLocalRotation;
    private float gameplayFieldOfView;
    private float gameplayNearClipPlane;
    private float gameplayFarClipPlane;
    private float gameplayOrthographicSize;

    public InputSystem_Actions Actions { get; private set; }

    private void Awake()
    {
        Actions = new InputSystem_Actions();

        if (cinemachineBrain == null || teaserCamera == null)
        {
            Debug.LogError("Assign the Cinemachine Brain and teaser camera.", this);
            enabled = false;
            return;
        }

        cinemachineBrain.enabled = false;
        teaserCamera.enabled = false;
        gameplayCamera = cinemachineBrain.ControlledObject.GetComponent<Camera>();
        gameplayPlayer = cinemachineBrain.ControlledObject.GetComponentInParent<Player>();

        if (gameplayCamera == null || gameplayPlayer == null)
        {
            Debug.LogError("The Cinemachine Brain must control the player's camera.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        Actions.Player.CinemachineCamera.performed += HandleCinemachineCamera;
        Actions.Enable();
    }

    private void OnDisable()
    {
        Actions.Player.CinemachineCamera.performed -= HandleCinemachineCamera;
        Actions.Disable();
        if (usingCinemachine)
            SetGameplayCamera();
    }

    private void OnDestroy()
    {
        Actions?.Dispose();
    }

    private void HandleCinemachineCamera(InputAction.CallbackContext context)
    {
        if (usingCinemachine)
            SetGameplayCamera();
        else
            SetCinemachineCamera();
    }

    private void SetGameplayCamera()
    {
        usingCinemachine = false;

        cinemachineBrain.enabled = false;
        teaserCamera.enabled = false;

        if (gameplayCamera != null)
        {
            gameplayCamera.transform.SetLocalPositionAndRotation(gameplayLocalPosition, gameplayLocalRotation);
            gameplayCamera.fieldOfView = gameplayFieldOfView;
            gameplayCamera.nearClipPlane = gameplayNearClipPlane;
            gameplayCamera.farClipPlane = gameplayFarClipPlane;
            gameplayCamera.orthographicSize = gameplayOrthographicSize;
        }

        suspendedController?.SetCinematicLook(false);
        suspendedController = null;
    }

    private void SetCinemachineCamera()
    {
        // The player controller is created by world initialization, after Awake.
        if (gameplayPlayer == null || gameplayPlayer.PlayerController == null)
            return;

        gameplayLocalPosition = gameplayCamera.transform.localPosition;
        gameplayLocalRotation = gameplayCamera.transform.localRotation;
        gameplayFieldOfView = gameplayCamera.fieldOfView;
        gameplayNearClipPlane = gameplayCamera.nearClipPlane;
        gameplayFarClipPlane = gameplayCamera.farClipPlane;
        gameplayOrthographicSize = gameplayCamera.orthographicSize;
        usingCinemachine = true;

        suspendedController = gameplayPlayer.PlayerController;
        suspendedController.SetCinematicLook(true);

        teaserCamera.enabled = true;
        cinemachineBrain.enabled = true;
    }
}
