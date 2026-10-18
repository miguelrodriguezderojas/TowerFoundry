# Enemy slow visuals

Every initialized enemy automatically gets an `EnemySlowVisuals` component. Existing enemy
prefabs need no manual changes. The component loads the shared settings from
`Assets/Resources/EnemySlowVisualSettings.asset`; a component added to a prefab manually
can instead reference a different settings asset.

## Flow

1. `EnemyAffecter.ApplySlow` adds a timed `MovementSlow` to `EnemyMovement`.
2. `EnemyMovement` removes expired effects and chooses the highest active percentage.
   Effects do not add together. A slow of 75 removes 75% of the base movement speed.
3. `SlowChanged` publishes changes to that effective percentage. Visuals have no separate
   effect-duration timer and stay visible while the enemy attacks or stands still.
4. On the first slow, `EnemySlowVisuals` creates a frost surface and a particle system.
   The frost fades in over 0.15 seconds; 10 ice fragments appear immediately, followed by
   5 fragments per second, capped at 32 live particles per enemy.
5. When the final slow expires, continuous emission stops, 5 thaw fragments appear,
   and the surface fades out over 0.3 seconds. Repeated hits while already slowed do
   not replay the application burst.
6. Despawn clears all particles, hides the frost and unsubscribes from the movement
   event. Respawn binds the new movement instance and reuses existing visual objects.

## Responsibilities

- `EnemyMovement`: expiration, strongest-effect selection, speed and state notification.
- `EnemySlowVisuals`: transitions, particle emission and lifecycle.
- `EnemyFrostOverlay`: a separate surface sharing the original meshes and skeletons;
  original materials remain untouched. Blend shapes are copied while visible.
- `EnemySlowVisualSettings`: editable colors/material references, opacity, transitions
  and particle budget. The frost material controls crystal density and its two colors.
- `EnemySlowVisualSetup`: optional editor menu to recreate missing settings/materials:
  **Tools > Tower Foundry > Create or Repair Enemy Slow Visuals**.

The frost shader uses procedural object-space noise and a view-dependent edge highlight.
It needs no downloaded textures and works on the enemies' palette-textured meshes.
All active slow strengths use the same readable coverage. This effect indicates a movement
slow; it does not change attack speed or introduce a full-freeze mechanic.

## Performance and limitations

Visual objects are allocated on the first slow and reused thereafter. Materials are shared;
opacity uses `MaterialPropertyBlock`. Hidden frost surfaces do not render. The additional
surface costs an extra mesh draw (and skinning for animated meshes) while visible. Particle
counts are bounded. Profile the target horde size on target hardware before increasing
coverage complexity or particle counts.

The pattern follows the renderer's object space, so it can shift slightly as a skinned mesh
deforms. Future prefabs using LODGroups need their frost renderers added to the corresponding
LOD entries; the current enemy prefabs do not use LODGroups.

## Verification

With this project open in Unity and outside Play Mode, run:

```powershell
.\Tools\Verification\VerifyEnemySlow.ps1
```

This runs isolated checks on ScoutEnemy, RollingEnemy, CrabEnemy and CrabBoss using preview
scenes. It checks shader compilation, strength ordering, expired effects, fallback speeds,
particle emission, original materials, pool cleanup and reuse. Before/after PNGs and the
check results are written to `Temp/`. The open gameplay scene is not modified. These checks
do not measure horde performance or replace a gameplay readability review.
