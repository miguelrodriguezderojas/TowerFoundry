using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hand Weapon Definition")]
public class HandWeaponDefinition : ScriptableObject
{
    public FireMode fireMode;

    public float shotsPerMinute = 600f;

    public int magazineSize = 30;

    public HandWeapon prefab;
}
