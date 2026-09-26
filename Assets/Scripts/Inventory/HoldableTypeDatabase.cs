using UnityEngine;

public static class HoldableTypeDatabase
{
    private static Sprite fpsWeaponIcon;
    private static Sprite turretModuleIcon;

    public static HoldableTypeData GetData(HoldableType type)
    {
        return type switch
        {
            HoldableType.FPSWeapon => new HoldableTypeData(
                "FPS Weapon", 
                fpsWeaponIcon ??= Resources.Load<Sprite>("TypeIcons/itemType_Gun")
            ),

            HoldableType.TurretModule => new HoldableTypeData(
                "Turret Module",
                turretModuleIcon ??= Resources.Load<Sprite>("TypeIcons/itemType_Turret")
            ),

            _ => new HoldableTypeData(
                "Unknown",
                null
            )
        };
    }
}

public struct HoldableTypeData
{
    public string DisplayName;
    public Sprite Icon;

    public HoldableTypeData(string displayName, Sprite icon)
    {
        DisplayName = displayName;
        Icon = icon;
    }
}