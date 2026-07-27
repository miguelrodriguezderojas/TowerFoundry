using UnityEngine;

[CreateAssetMenu(
    fileName = "PlayerLookConfig",
    menuName = "Tower Foundry/Player/Look Config")]
public class PlayerLookConfig : ScriptableObject
{
    public float defaultSensitivity = 1f;

    public float minPitch = -90f;

    public float maxPitch = 90f;

    public bool invertYByDefault = false;
}