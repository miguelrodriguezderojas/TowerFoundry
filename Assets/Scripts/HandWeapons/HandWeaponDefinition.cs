using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Hand Weapon Definition")]
public class HandWeaponDefinition : ScriptableObject
{
    public string weaponName;
    public Sprite icon;
    public int price;
    public FireMode fireMode;
    public int magazineSize = 30;
    public int magazinePrice = 10;
    public int startingAmmo = 120;
    public float reloadTime = 1f;
    public HandWeapon prefab;
    public ProjectileDefinition projectileDefinition;
    public WeaponFireStats fireStats = new WeaponFireStats
    {
        shotsPerMinute = 600f, range = 100f, projectileSpeed = 50f, directDamage = 10f
    };
    public List<HitType> hitTypes = new();
    public List<HitEffect> hitEffects = new();
    public LayerMask targetLayers = 1 << 8;

    public SoundDefinition shotSfx;
}
