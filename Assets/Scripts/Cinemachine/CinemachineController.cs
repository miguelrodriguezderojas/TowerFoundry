using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

[DefaultExecutionOrder(-100)]
public class CinemachineController : MonoBehaviour
{
    [SerializeField] private CinemachineBrain cinemachineBrain;
    [SerializeField] private CinemachineCamera teaserCamera;

    private bool usingCinemachine;
    private Camera gameplayCamera;
    private Player gameplayPlayer;
    private PlayerController suspendedController;
    private PlayableDirector cinematicDirector;
    private Vector3 gameplayLocalPosition;
    private Quaternion gameplayLocalRotation;
    private float gameplayFieldOfView;
    private float gameplayNearClipPlane;
    private float gameplayFarClipPlane;
    private float gameplayOrthographicSize;

    public InputSystem_Actions Actions { get; private set; }

    public CinemachineCamera CurrentCinemachineCamera => teaserCamera;

    public void AssignCinemachineCamera(CinemachineCamera camera)
    {
        if (camera == null || camera == teaserCamera)
            return;

        cinematicDirector?.Stop();
        if (teaserCamera != null)
            teaserCamera.enabled = false;

        teaserCamera = camera;
        cinematicDirector = teaserCamera.GetComponent<PlayableDirector>();
        if (cinematicDirector != null)
        {
            cinematicDirector.playOnAwake = false;
            cinematicDirector.Stop();
        }

        // Preserve the current view and the saved gameplay pose when replacing a shot.
        teaserCamera.enabled = usingCinemachine;
    }

    private void Awake()
    {
        Actions = new InputSystem_Actions();

        if (cinemachineBrain == null)
        {
            Debug.LogError("Assign the Cinemachine Brain.", this);
            enabled = false;
            return;
        }

        cinemachineBrain.enabled = false;
        if (teaserCamera != null)
            teaserCamera.enabled = false;
        cinematicDirector = teaserCamera != null ? teaserCamera.GetComponent<PlayableDirector>() : null;
        if (cinematicDirector != null)
        {
            cinematicDirector.playOnAwake = false;
            cinematicDirector.Stop();
        }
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
        Actions.Player.StartTimeline.performed += HandleStartTimeline;
        Actions.Enable();
    }

    private void OnDisable()
    {
        Actions.Player.CinemachineCamera.performed -= HandleCinemachineCamera;
        Actions.Player.StartTimeline.performed -= HandleStartTimeline;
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

        // Stop animation/Timeline overrides before restoring the gameplay pose.
        cinematicDirector?.Stop();
        cinemachineBrain.enabled = false;
        if (teaserCamera != null)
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

    private void HandleStartTimeline(InputAction.CallbackContext context)
    {
        if (!usingCinemachine || cinematicDirector == null || cinematicDirector.playableAsset == null)
            return;

        cinematicDirector.Stop();
        cinematicDirector.time = 0;
        cinematicDirector.Play();
    }

    private void SetCinemachineCamera()
    {
        // The player controller is created by world initialization, after Awake.
        if (teaserCamera == null || gameplayPlayer == null || gameplayPlayer.PlayerController == null)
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
