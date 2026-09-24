# Interfaces: estructura y mantenimiento

Las interfaces se configuran en `Assets/Scenes/MenuScene.unity`,
`Assets/Scenes/GameScene.unity` y los prefabs de `Assets/Prefabs/UI`.
Los generadores, validadores y capturadores de `Assets/Editor` se retiraron:
el juego utiliza el contenido guardado, no esas herramientas.

## Responsabilidades que se conservan

| Interfaz | Código y configuración |
| --- | --- |
| Menú y carga | `UI/MainMenu`: botones, cambio de escena y presentación de carga. |
| Pausa y derrota | `UI/Pause`, `UI/GameOver`: apertura, cierre y acciones. |
| Inventario | `Inventory/InventoryUI`, `InventorySlotUI`, `InventoryItemDetails`: slots, selección, ocupación y detalles del objeto. |
| Armas y economía | `UI/HandWeaponUI`, `EconomyUI`: información actualizada del jugador. |
| Armería | `UI/Armory`: catálogo generado desde las definiciones, compras y munición por instancia. |
| Banco de trabajo | `WorkBenchUI`, `ModuleCard` y `TechTree*`: fabricación, ramas, distribución y conexiones del árbol. |
| Torretas | `TurretUI`, `TurretInspectionView`, `TurretModulePreviewUI`, `ModuleStatus`: inspección y cambios de estadísticas. |
| Consola y recompensas | `UI/BaseConsole`: oleadas, enemigos, radar, tarjetas y selección de recompensas. |
| Investigación | `UI/ResearchConsole`: compra de investigación y selección de resultados. |
| Brújula y entradas | `UI/Compass`, `UI/EntryState`: orientación, avisos y estado de entradas. |
| Almacenamiento y vida | `StorageUI`, `StorageReadoutFeedback`, `HPProgressBar`, `PreviewProgressBar`, `BillboardCanvas`. |
| Notificaciones | `Notifications`: peticiones, contenedores y representación de avisos. |
| Comportamiento compartido | `CoordinatedUI`, `IInterface`, `HologramReveal`: coordinación y presentación. |

Las rutas abreviadas de código son relativas a `Assets/Scripts`.
Se conservan los componentes de CleanFlatUI y su paquete: las escenas utilizan
sus pestañas, botones y barras de progreso. No son generadores desechables de la UI.

## Cómo editar

- Editar paneles, textos, anclajes, tamaños y referencias en el Inspector, fuera de Play Mode.
- Editar el prefab para cambiar la apariencia común de tarjetas y slots;
  revisar los overrides de las instancias existentes.
- Mantener los scripts de presentación: algunos dibujan gráficos, ajustan el
  tamaño, animan transiciones o actualizan información durante la partida.
- Armería y árbol tecnológico generan contenido según sus definiciones.
  No sustituir esa generación por una lista fija de tarjetas.
- `TechTreeUI` mantiene su menú contextual `Rebuild technology tree`.
- `InventorySlotUI` todavía crea el pie de detalles del objeto en ejecución;
  eliminar las herramientas de editor no cambia este comportamiento.
- Guardar escenas y prefabs después de editar. No hay un comando externo que
  deba ejecutarse para aplicar el diseño al iniciar el juego.

Los paneles de banco de trabajo, consola de oleadas, investigación, armería,
pausa y derrota utilizan dimensiones y escala manuales del RectTransform.
Se retiró WorkbenchTerminalFit conservando el tamaño y la escala existentes
en la escena: Width, Height y Scale ya no se sobrescriben por ese componente.
El CanvasScaler sigue adaptando el Canvas a la resolución; los paneles ya no
se ajustan individualmente al espacio del padre. Revisar su encaje al cambiar
dimensiones o relación de aspecto. Los anclajes centrales se conservan.

## Limpieza de septiembre de 2026

Se retiraron los diseñadores, validadores y `MainMenuPreview` de `Assets/Editor`,
incluidos los auxiliares de terreno, economía y módulos. Se retiró también
`BuyModuleButton` y su prefab antiguo sin consumidores; la fabricación actual
utiliza `ModuleCard`. Las texturas, prefabs y assets generados se conservan.
Las comprobaciones y capturas históricas documentadas en otras carpetas no
representan pruebas ejecutadas después de esta limpieza.

Para comprobar cambios futuros: abrir menú y partida, revisar pausa/derrota,
selección y detalles del inventario, compras, investigación, fabricación,
inspección de torretas, recompensas, HUD y notificaciones. Comprobar cierre,
reapertura y ajuste a las resoluciones soportadas.

Verificación tras la limpieza: Unity recompiló sin errores. Se inspeccionaron
MenuScene, GameScene y sus 176 prefabs dependientes (9.867 objetos contando
instancias y prefabs), sin componentes con scripts ausentes. No quedaron
referencias en Assets, Packages o ProjectSettings a las clases eliminadas.
No se realizó una partida completa ni una build del ejecutable.
