using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Tower Foundry/Modules/Weapon Module Definition")]
public class WeaponModuleDefinition : ModuleDefinition
{
    public bool AimFloor = false;
}

[Serializable]
public struct ProjectileVisual
{
    public Projectile BulletPrefab;

    public PoolableParticleSystem ImpactPrefab;

    public PoolableParticleSystem MuzzleFlashVfx;

    public SoundDefinition ShotSfx;
}