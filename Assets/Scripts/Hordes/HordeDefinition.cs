using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hordes/Horde Definition", fileName = "Horde_")]
public class HordeDefinition : ScriptableObject
{
    [SerializeField]
    private HordeAction[] actions;

    public HordeAction[] Actions => actions;
}