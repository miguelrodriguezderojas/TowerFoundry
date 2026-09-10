# Vórtice de aspiración del MultiTool

El prefab `Assets/Prefabs/MultiTool.prefab` conserva su referencia a
`Assets/VFX/MultitoolAttractVFX.prefab`, bajo `MuzzleOrigin`. Este último contiene
un único ParticleSystem y el componente `MultiToolSuctionVFX`; se reutiliza el
material energético existente. Se han retirado los cinco emisores secundarios
anteriores del prefab de aspiración.

## Mecánica y orientación

`PlayerHeldController` llama a `MultiTool.UseItem` / `CancelUseItem` desde la
acción PrimaryUse. `MultiToolAttractor` sigue buscando desde la cámara, cada
0,1 s, dentro de una esfera de radio 5 m y un semiángulo de 35°; el destino de
las tuercas sigue siendo `MuzzleOrigin`. No se cambia la búsqueda ni el movimiento
de las tuercas. Guardar o tirar la herramienta cancela también la aspiración,
porque en esas situaciones puede no llegar la cancelación de PrimaryUse.

El VFX recibe el radio y ángulo configurados al inicializar el MultiTool. Su
origen sigue la punta y su eje sigue la orientación de la cámara, que se obtiene
una vez por activación. Las partículas y trails se simulan en espacio local y
acompañan los movimientos de cámara. El cono es una representación compacta de
la fuerza, no una delimitación exacta del volumen de detección desde la cámara.

## Ajustes en el Inspector

Seleccionar `MultiTool / MuzzleOrigin / MultitoolAttractVFX`, componente
`MultiToolSuctionVFX`. Para cambiar los valores por defecto de todas las armas,
editar el prefab del VFX. Los parámetros se configuran antes de entrar en Play.

| Parámetro | Función / valor inicial |
| --- | --- |
| Length Fraction | Longitud relativa al alcance: 0,5 → 2,5 m |
| Radius Fraction | Fracción del radio del cono: 0,32 → aproximadamente 0,56 m |
| Final Radius / Absorption Offset | Radio y distancia al terminar junto a la punta: 0,015 / 0,025 m |
| Particles Per Second / Max Particles | Emisión de 65/s; límite de 160 |
| Suction Speed / Max Lifetime | 3,5 m/s; duración máxima de tránsito 1,2 s |
| Rotation Speed | 540 grados/s; cambiar el signo invierte el giro |
| Speed / Radius / Size Variation | Variación estable por partícula |
| Particle Size / Particle Color | Tamaño base 0,025 m y color cian con transparencia |
| Fade In / Out Fraction | Entrada y salida suaves como fracción del recorrido |
| Trail Ratio / Lifetime / Width | Proporción, duración y grosor de las estelas |

La anchura se calcula con el ángulo de recogida y se limita a la sección de la
esfera de alcance. Max Lifetime limita la duración: si la longitud exige más
tiempo a la velocidad indicada, el recorrido se acelera. El ParticleSystem
gestiona las edades y el renderizado; el controlador calcula la hélice según
la edad normalizada. Su emisión nativa permanece desactivada intencionadamente.

No se crean objetos ni materiales por frame. Se reutiliza un buffer de partículas
y no hay búsquedas, colisiones ni físicas por partícula. Al soltar PrimaryUse
cesan las emisiones y las partículas existentes terminan. Al desactivar el
objeto se limpian para evitar residuos al reequiparlo.

## Verificación

Comprobado mediante simulación del prefab en una escena temporal de Unity:
flujo estable (48 partículas con estos valores), giro, reducción de radio y
distancia, seguimiento del origen, fin sin nuevas emisiones, reinicio y limpieza
al desactivar. Se inspeccionó también un render aislado del efecto.

Comprobación visual recomendada en partida: mantener PrimaryUse y girar la
cámara; soltar y reactivar rápidamente; cambiar de objeto y tirar la herramienta;
verificar la lectura sobre fondos claros y oscuros, y la recogida de tuercas en
los bordes del cono. La simulación aislada no sustituye esta revisión en primera
persona con el escenario y la iluminación finales.
