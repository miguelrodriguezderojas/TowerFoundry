# Workbench industrial terminal

> Las herramientas de generación y validación del editor se retiraron. Editar la UI en la escena y sus prefabs; ver [mantenimiento de interfaces](../UI.md). Las capturas y pruebas descritas abajo son históricas.

The module grid has been replaced by an automatic horizontal technology tree. See [the current tree documentation](TECH-TREE.md) for generation, layout settings and validation.

Open `Assets/Scenes/GameScene.unity` and interact with the existing workbench in Play Mode.
The interface is authored under `UI/UI/Canvas/WorkbenchUI/Background/TerminalMonitor`.
The monitor is a diegetic-style overlay with a hardware bezel; the existing interaction system still opens it. It does not add a world-space mesh or change the player's camera.

## Layout and assets

- TerminalMonitor: scalable 1680 x 900 workstation, hardware labels, bezel and power light.
- ScreenBezel/ScreenSurface: software header, available funds, close control, ModuleBrowser and workflow footer.
- ModuleBrowser: existing CleanFlatUI main tabs and weapon subtabs, with their original view references.
- TechTreeContent: automatic tier columns, orthogonal dependency connections and two-axis scrolling inside each existing view. ModuleCards are reused or generated from TechTreeDefinition.
- `Assets/UI/WorkbenchTerminal/TerminalPanel.png`: neutral chamfered 9-sliced panel, 12 px borders; tintable for hardware, cards, tabs and funds.
- `Assets/UI/WorkbenchTerminal/TerminalGrid.png`: subtle tiled screen grid.
- `Assets/Prefabs/UI/Workbench/ModuleCard.prefab`: updated reusable card using existing module icons and price/section references.

Labels use English to match the existing interface. The currency is still ScrewStorage; no new wallet or currency was introduced.

## Logic changes

WorkBench still validates affordability, debits ScrewStorage, unlocks through TechTreeManager and spawns the original WorldModule prefab. TechTreeDefinition and prerequisites are unchanged.

ModuleCard adds optional state text and an accent indicator. It disables unavailable actions and displays insufficient funds. WorkBenchUI forwards balance updates to all cards and refreshes all card states after research, so dependent modules update immediately. The original click-outside close and the visible header close share the same player-close handler.

## Iteration

Edit the saved scene and ModuleCard prefab in the Inspector. TerminalMonitor dimensions and scale are configured manually on its RectTransform; the automatic fitting component was removed while preserving the saved appearance. CanvasScaler still scales the Canvas for the screen resolution. TechTreeUI controls dynamic tree layout. Generated panel and grid textures remain in Assets/UI/WorkbenchTerminal.

## Historical validation

The retired validator checked commerce, references, tabs and layout on an isolated copy. The existing previews are historical.

For a final gameplay check, open the workbench, change all categories, unlock a blueprint, buy a module and confirm it appears at the existing spawn point. Also check click-outside and X closing, plus mouse-wheel scrolling when a category overflows.

Verified in Unity Editor 6000.6.0f1 on 2026-09-09:

- Compilation and integration validation passed.
- All 20 card references and serialized object references passed.
- Fresh prerequisite chain, free root unlock, paid dependent unlock and immediate UI refresh passed.
- Insufficient funds, exact purchase debit, spawned WorldModule and balance update passed.
- Four main tabs, three weapon subtabs, header X and backdrop close passed.
- Monitor bounds validated and previews visually reviewed at 1920 x 1080 and 1280 x 1024.

These are editor integration checks and rendered previews, not a full manual gameplay session.
