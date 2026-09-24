# HUD de inventario

> Las herramientas de generación y validación del editor se retiraron. Editar la UI en la escena y sus prefabs; ver [mantenimiento de interfaces](../UI.md). Las capturas y pruebas descritas abajo son históricas.

Diseño aplicado a `Assets/Scenes/GameScene.unity` y al prefab existente
`Assets/Prefabs/UI/Inventory/InventorySlot.prefab`.

Carcasa de 776 × 112 unidades, centrada abajo con margen de 24; conserva el
CanvasScaler existente (1920 × 1080, ajuste combinado de ancho/alto).
Nueve alojamientos con separación de 3 unidades, números 1–9, paneles recortados
y paleta del Workbench. Selección menta con borde y dos segmentos luminosos;
fondos vacíos atenuados y marcador central. Todos los gráficos ignoran raycasts.

`InventoryUI`, `PlayerInventory`, controles y equipamiento permanecen intactos.
`InventorySlotUI` únicamente actualiza la presentación desde sus métodos
existentes: visibilidad del icono y marcador, fondo y color de los acentos.
InventorySlotUI también actualiza los detalles del objeto y comprueba su destrucción en LateUpdate.

Editar el diseño directamente en GameScene y en InventorySlot.prefab. Mantener las referencias de los nueve slots y sus colores en InventoryUI.

Validación histórica ejecutada correctamente en Unity. Capturas adjuntas: 1920×1080,
1280×720, 1280×1024 y 2560×1080. Contienen cuatro objetos de muestra únicamente
en la copia temporal; no se añaden objetos al inventario real. Revisadas
visualmente. No se ha realizado una sesión de combate en Play Mode.
