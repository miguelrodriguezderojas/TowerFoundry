# HUD de inventario

Diseño aplicado a `Assets/Scenes/SampleScene.unity` y al prefab existente
`Assets/Prefabs/UI/Inventory/InventorySlot.prefab`.

Carcasa de 776 × 112 unidades, centrada abajo con margen de 24; conserva el
CanvasScaler existente (1920 × 1080, ajuste combinado de ancho/alto).
Nueve alojamientos con separación de 3 unidades, números 1–9, paneles recortados
y paleta del Workbench. Selección menta con borde y dos segmentos luminosos;
fondos vacíos atenuados y marcador central. Todos los gráficos ignoran raycasts.

`InventoryUI`, `PlayerInventory`, controles y equipamiento permanecen intactos.
`InventorySlotUI` únicamente actualiza la presentación desde sus métodos
existentes: visibilidad del icono y marcador, fondo y color de los acentos.
No hay Update, animaciones, nuevas suscripciones ni lógica de selección duplicada.

Herramientas en **Tools > Tower Foundry**:

- **Apply inventory terminal design**: reaplica el estilo al prefab y a los
  nueve slots referenciados, y guarda la escena abierta. Usar fuera de Play Mode.
- **Validate inventory terminal**: valida en una escena de previsualización
  independiente los nueve números/referencias, los nueve estados de selección,
  SetItem/DropItem, ausencia de raycasts y encaje en cuatro resoluciones.

Validación ejecutada correctamente en Unity. Capturas adjuntas: 1920×1080,
1280×720, 1280×1024 y 2560×1080. Contienen cuatro objetos de muestra únicamente
en la copia temporal; no se añaden objetos al inventario real. Revisadas
visualmente. No se ha realizado una sesión de combate en Play Mode.
