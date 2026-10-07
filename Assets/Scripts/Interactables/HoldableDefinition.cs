using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Holdable Definition")]
public class HoldableDefinition : ScriptableObject
{
    public string HoldableName;

    public Sprite HoldableSprite;

    public HoldableType HoldableType;
}
