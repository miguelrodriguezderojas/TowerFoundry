using UnityEngine;

public class PlayerLook
{
    private readonly Transform playerTransform;
    private readonly Transform cameraTransform;
    private readonly PlayerLookConfig config;

    private Vector2 lookInput;

    private float pitch;

    public PlayerLook(Transform playerTransform, Transform cameraTransform, PlayerLookConfig config)
    {
        this.playerTransform = playerTransform;
        this.cameraTransform = cameraTransform;
        this.config = config;
    }

    public void SetLookInput(Vector2 input)
    {
        lookInput = input;
    }

    public void Tick(float deltaTime)
    {
        HandleLook(deltaTime);
    }

    private void HandleLook(float deltaTime)
    {
        float mouseX = lookInput.x * config.defaultSensitivity * deltaTime;
        float mouseY = lookInput.y * config.defaultSensitivity * deltaTime;

        // Rotación vertical (cámara)
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, config.minPitch, config.maxPitch);

        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Rotación horizontal (jugador)
        playerTransform.Rotate(Vector3.up * mouseX);
    }
}
