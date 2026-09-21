# CompassUI — Vector / Nav

Rediseño aplicado a `Assets/Scenes/GameScene.unity`. Instrumento circular de visor, con cian de las otras interfaces de Tower Foundry y ámbar para amenazas. Gráficos vectoriales de Unity UI, sin texturas nuevas, shaders especiales ni dependencia de bloom.

## Composición

Medidas en unidades del Canvas existente (referencia 1920 × 1080):

| Elemento | Medida / tratamiento |
| --- | --- |
| Widget | 248 × 282; anclaje superior izquierdo; margen 24 |
| Carcasa circular | Diámetro 228; azul negro translúcido; arcos cian segmentados |
| Dial giratorio | Diámetro 164; marcas cada 5°, principales cada 30° |
| Cardinales | N / E / S / W a radio 64; tamaño 17; orientación legible |
| Indicador fijo | Flecha bicolor central; lectura de rumbo en grados |
| Warnings | 28 × 28; radio orbital 102; triángulo ámbar con halo y centro oscuro |
| Rótulos | Cabecera 11; pie 9; respaldos estrechos para escenarios luminosos |

El círculo permite ver todas las direcciones sin ocultar amenazas tras una máscara semicircular. La separación entre dial y alertas mantiene legibles las cuatro alertas activas.

## Jerarquía

```text
CompassUI                         CompassUI + CompassPresentation
├── TacticalHousing               Fondo circular y arcos fijos
├── PerimeterGlint                Destello de perímetro independiente
├── HeaderBacking / FooterBacking
├── CompassParent                 MISMA referencia; rota con el jugador
│   ├── PrecisionDial             Marcas de orientación
│   ├── Compass                   Image original conservado y deshabilitado
│   ├── CardinalN / E / S / W      Posiciones giratorias; letras derechas
│   └── North/East/West/SouthWarning  Objetos y CompassWarning originales
│       └── ThreatGlyph           Gráfico de alerta + CanvasGroup
├── FixedArrow                    MISMO objeto; fuera del contenedor giratorio
│   └── HeadingPointer
├── HeadingDegrees / HeadingCaption
└── DeviceLabel / DeviceIndex / Footer / raíles
```

`CompassUI.cs` permanece intacto. `CompassWarning` conserva su corrección de rotación global a identidad, ejecutándola ahora en `LateUpdate`, después del giro del padre. La presentación no activa ni desactiva warnings y no interpreta presencia de enemigos. Las imágenes antiguas se conservan deshabilitadas para no eliminar sus referencias.

## Feedback

`CompassPresentation`, en el Inspector del widget, permite desactivar `Animate`, ajustar `Pulse Amplitude` y `Pulse Period`. Por defecto: pulso de opacidad 0,855–0,985 en 3,6 segundos, sin cambios de escala; destello pequeño a 9°/s sobre el perímetro interior. No se añaden parpadeos rápidos. La flecha fija y la lectura de rumbo no pulsan.

La futura lógica de amenazas puede seguir usando `SetActive` en cada warning original. El icono visual y su pulso quedan contenidos en ese warning. Todos los gráficos tienen `Raycast Target` desactivado.

## Edición y verificación

- `Tools > Tower Foundry > Apply tactical compass` reaplica el diseño en la escena abierta. Admite Undo y no guarda la escena automáticamente.
- `Tools > Tower Foundry > Validate tactical compass` verifica rumbo, órbitas, orientación, visibilidad independiente y raycasts en una escena temporal, y regenera `compass-review.png`.
- La imagen muestra renders reales de Unity a 0°, 67°, 180° y 275° sobre fondos oscuro y claro. La validación funcional también recorre 37°, 90°, 270° y 359°.
- Comprobado también en Play Mode dentro de GameScene: widget visible arriba a la izquierda y rumbo 180° correspondiente a la orientación inicial del jugador. El Editor queda fuera de Play Mode.

Los tamaños responden al CanvasScaler existente. Para otro tamaño del widget conviene escalar el conjunto proporcionalmente, manteniendo la separación entre cardinales y warnings.
