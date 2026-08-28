using UnityEngine;
public class PlayerMovement
{
    private CharacterController characterController;
    private Transform playerTransform;
    private PlayerMovementConfig playerMovementConfig;

    private readonly PlayerMovementState state = new();

    public PlayerMovement(CharacterController characterController, Transform playerTransform, PlayerMovementConfig playerMovementConfig)
    {
        this.characterController = characterController;
        this.playerTransform = playerTransform;
        this.playerMovementConfig = playerMovementConfig;
    }

    public void SetMoveInput(Vector2 input)
    {
        state.MoveInput = input;
    }

    public void SetSprintRequested(bool sprint)
    {
        state.SprintRequested = sprint;
    }

    public void SetJumpRequest()
    {
        state.JumpRequested = true;
    }

    public void Tick(float deltaTime)
    {
        UpdateGroundState();

        HandleJump();

        HandleGravity(deltaTime);

        HandleMovement(deltaTime);

        MoveCharacter(deltaTime);
    }

    private void UpdateGroundState()
    {
        state.IsGrounded = characterController.isGrounded;
    }

    private void HandleGravity(float deltaTime)
    {
        if (state.IsGrounded)
        {
            if (state.Velocity.y < 0f)
                state.Velocity.y = -2f;

            return;
        }

        state.Velocity.y += playerMovementConfig.gravity * deltaTime;
    }

    private void HandleMovement(float deltaTime)
    {
        float verticalVelocity = state.Velocity.y;

        Vector3 moveDirection = playerTransform.right * state.MoveInput.x + playerTransform.forward * state.MoveInput.y;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        bool sprinting = state.SprintRequested && state.IsMoving;

        float speed = sprinting
            ? playerMovementConfig.sprintSpeed
            : playerMovementConfig.walkSpeed;

        Vector3 targetVelocity = moveDirection * speed;

        if (state.IsGrounded)
        {
            state.Velocity = targetVelocity;
            state.Velocity.y = verticalVelocity;
        }
        else
        {
            Vector3 horizontalVelocity = new Vector3(state.Velocity.x, 0f, state.Velocity.z);

            Vector3 groundVelocity = moveDirection * speed;

            Vector3 airVelocity = Vector3.Lerp(
                horizontalVelocity,
                groundVelocity,
                playerMovementConfig.airControl
            );

            state.Velocity = new Vector3(airVelocity.x, verticalVelocity, airVelocity.z);
        }
    }

    private void MoveCharacter(float deltaTime)
    {
        characterController.Move(state.Velocity * deltaTime);
    }

    private void HandleJump()
    {
        if (!state.JumpRequested)
            return;

        state.JumpRequested = false;

        if (!state.IsGrounded)
            return;

        state.Velocity.y = Mathf.Sqrt(
            playerMovementConfig.jumpHeight *
            -2f *
            playerMovementConfig.gravity);
    }

    public void ClearMoveInput()
    {
        state.MoveInput = Vector2.zero;
    }

}

internal class PlayerMovementState
{
    public Vector2 MoveInput;

    public bool SprintRequested;

    public bool JumpRequested;

    public bool IsGrounded;

    public Vector3 Velocity;

    public bool IsMoving =>
    MoveInput.sqrMagnitude > 0.01f;
}
