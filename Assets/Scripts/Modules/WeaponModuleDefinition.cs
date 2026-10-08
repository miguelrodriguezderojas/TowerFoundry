using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Modules/Weapon Module Definition")]
public class WeaponModuleDefinition : ModuleDefinition
{
    public bool AimFloor = false;

    public ProjectileVisual ProjectileVisual;

    public TurretFireType FireType;
}

[Serializable]
public struct ProjectileVisual
{
    public Projectile BulletPrefab;

    public ParticleSystem MuzzleFlashVfx;

    public SoundDefinition ShotSfx;
}