using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerMovementConfig",
    menuName = "Tower Foundry/Player/Movement Config")]
public class PlayerMovementConfig : ScriptableObject
{
    [Header("Movement")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;

    [Header("Jump")]
    public float jumpHeight = 1.5f;

    [Header("Air")]
    [Range(0f, 1f)]
    public float airControl = 0f;

    [Header("Gravity")]
    public float gravity = -9.81f;

    [Header("Ground Check")]
    public float groundedOffset = 0.1f;
}