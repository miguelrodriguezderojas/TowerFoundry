# Turret inspection terminal

The turret HUD in SampleScene has three states managed by TurretUI: Hidden, Preview and Inspect. TurretFinder still supplies hover/selection events; Player still owns cursor and movement locking and Escape. Opening inspection pins the selected turret until the existing close flow runs. The X button also uses Player.CloseUI.

Preview shows identity, activation status, range, firing rate, damage types, effects and global condition. Inspect unfolds horizontally in 0.22 seconds (unscaled time), retaining preview and adding scrollable categorized statistics, installed module condition and existing orientation/removal controls. Raycasts and controls are gated immediately on leaving inspection. The layout fits the available canvas dimensions.

TurretInspectionView reads TurretStats, including existing placement preview deltas, and filters damage/effect sections using CombatCapabilities. It does not calculate combat statistics. There is no StunAmount in this project. Turret.GetCurrentCondition exposes the existing TurretWear average. Existing wear values mean remaining condition: 100 is new, 0 is depleted. The HUD shows both condition and wear explicitly; module bars show condition, with amber at <=60 and red at <=25.

The scene hierarchy is authored and editable; no UI is constructed at runtime. The designer reuses the existing name/status/cost references, module status components and rotation/removal buttons. Original weight/power widgets remain inactive with their references intact. Scene module rows are unpacked to allow the inspection layout; the shared ModuleStatusUI prefab is unchanged. Existing Workbench font and palette are reused.

## Editing and verification

- Tools > Tower Foundry > Apply turret terminal design rebuilds the layout in the open scene and saves that scene. Exit Play Mode first.
- Tools > Tower Foundry > Validate turret terminal runs isolated editor checks and renders PNGs here. Its screenshots use existing module definitions with fixture condition values; all damage/effect categories are forced visible to exercise scrolling.
- In gameplay, aim at a built turret, interact, scroll the statistics, rotate both ways, then close with Escape/X while still aiming. Move aim away to hide the preview. Check firing wear updates, placement deltas, module removal and Workbench suppression.


Verified in Unity Editor 6000.6.0f1 on 2026-09-10: compilation, all three UI states, close with/without pointed turret, pinned inspection selection, preview input gating, rotation, capability filtering, module condition labels, existing global wear average, statistics overflow, and 437 component/reference checks passed. Rendered previews at 1920x1080 and 1280x720 were visually reviewed. A manual gameplay session was not performed.

## Contextual module contribution card

In Preview, QuickStatus now shows current combat values only. The smaller ModulePreview card to its right identifies the equipped module currently evaluated by placement and lists only nonzero effective deltas (mint positive, coral negative). Percentage modifiers use their effective stat change, matching the existing Inspect calculation; e.g. +20% on 500 shots/min displays +100, not a second percentage calculation. The card fades in over 0.16 seconds and never captures input. Its height adapts to the changed-stat count, with text fitting for unusually long lists.

WorldModule still owns placement evaluation and cleanup. Turret records PreviewModule inside its existing PreviewApplyModuleStats/ClearPreviewModuleStats flow. TurretStats.GetPreviewChanges compares its existing calculated current/preview values. TurretModulePreviewUI only formats that collection. Hidden, Inspect, clearing placement, losing the turret, unequipping and destroying the module hide the card. Inspect retains the existing inline deltas.

The terminal validator also checks signed/multiplier deltas, unchanged baseline, module identity, zero filtering, Inspect preservation and placement cleanup, and renders module-preview images.

Module card verification passed on 2026-09-10: isolated base stats 100 range / 50 precision / 100 shots per minute with +15 range, -5 precision and +20% rate produce exactly three rows (+15, -5, +20). Baseline values remain unchanged; Inspect retains deltas; zero changes, clearing, unequipping and target loss are covered. Captures were generated at 1920x1080 and 1280x720; the 720p comparison was visually reviewed. Play Mode startup completed with zero Console errors and no orphan Inspectors after authoring/validation.
