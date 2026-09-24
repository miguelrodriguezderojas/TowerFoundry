# Árbol tecnológico horizontal de WorkbenchUI

> Las herramientas de generación y validación del editor se retiraron. Editar la UI en la escena y sus prefabs; ver [mantenimiento de interfaces](../UI.md). Las capturas y pruebas descritas abajo son históricas.

La escena `Assets/Scenes/GameScene.unity` mantiene el monitor industrial, las cuatro tabs y las tres subcategorías de armas. Cada vista contiene ahora un árbol horizontal, en lugar de una rejilla.

## Uso y generación

1. Añade una `TechTreeItemDefinition` a la lista `Items` del `TechTreeDefinition` que utiliza TechTreeManager.
2. Asigna su ModuleDefinition y sus Prerequisites, como hasta ahora.
3. Al entrar en Play Mode se crean las tarjetas que faltan y se recalcula el árbol. No hay que colocar la tarjeta ni añadirla a WorkBenchUI.moduleCards manualmente.
4. Para actualizar también la escena guardada fuera de Play Mode, usa el menú contextual **Rebuild technology tree** de TechTreeUI y guarda la escena.

Los módulos existentes conservan su categoría. Un módulo nuevo hereda las ramas de sus requisitos del mismo tipo (ModuleSlot). Si es raíz o no tiene requisitos de su tipo, aparece en la primera rama de ese tipo: Foundations, Structures, Ballistic para Weapon, o Batteries. Las listas Category Seeds de TechTreeBranchUI permiten asignar explícitamente una categoría distinta a una nueva raíz. No definen tiers ni posiciones.

Cuando un requisito pertenece a otra categoría, se incluye también como nodo en la rama dependiente. Esto mantiene visibles todas las conexiones; las tarjetas que representan la misma tecnología comparten el estado real y la acción de compra.

## Distribución y navegación

En TechTreeUI, dentro de WorkbenchUI, `Layout` permite ajustar Node Size, Column Gap, Row Gap, Padding y Heading Height. Usa su menú contextual **Rebuild technology tree** después de editar el layout.

- Tier 0: sin requisitos.
- Resto: máximo tier de todos los requisitos más uno.
- Una columna por tier, varios nodos apilados y centrados por columna.
- Orden estable basado en los requisitos para acercar nodos relacionados.
- Content calcula sus dimensiones a partir del grafo, sin GridLayoutGroup ni ContentSizeFitter.
- Arrastra el área del árbol o utiliza las barras de desplazamiento. Se permite scroll horizontal y vertical; las barras se ocultan si no hacen falta.
- Las líneas se dibujan detrás de las tarjetas, con flechas y codos. Los saltos de varios tiers utilizan canales superiores reservados para no atravesar nodos intermedios.
- Gris: requisito pendiente. Verde: requisito desbloqueado. Ámbar: camino disponible para investigar. Los estados se actualizan con los eventos existentes.

## Arquitectura

- `TechTreeGraph`: validación y orden topológico iterativo. Detecta ciclos con nombres, autorrequisitos, referencias nulas y requisitos ausentes de Items. No utiliza recursión.
- `TechTreeLayout`: cálculo puro de posiciones y dimensiones.
- `TechTreeUI`: asignación a ramas y coordinación de la generación.
- `TechTreeBranchUI`: reutiliza/crea ModuleCards, aplica posiciones, genera cabeceras de tier y aristas.
- `TechTreeConnectionUI`: una malla MaskableGraphic por rama; ignora raycasts, respeta el viewport y sigue los RectTransforms.
- `ModuleCard`: mantiene icono, nombre, precio, estado y acciones. Bind permite inicializar nuevas tarjetas.
- `WorkBenchUI`: mantiene una lista actualizada de tarjetas y un único evento de selección estable.
- `WorkBench`: se suscribe a ese evento, incluso antes de generarse los nodos. Sus métodos de coste, desbloqueo y compra no cambian.

TechTreeManager valida el asset antes de inicializar el progreso. Un grafo inválido muestra un error legible en consola y en las vistas del árbol; sus nodos quedan ocultos hasta corregirlo y reconstruirlo.

## Comprobaciones

El validador retirado comprobaba en una escena temporal:

- Ejemplo A-F con tiers 0,1,1,2,2,3, varios padres y salto de tier.
- Tamaño automático, espaciado y ausencia de solapamientos.
- Ciclos, autorrequisitos, referencias nulas y requisitos fuera de Items.
- Conexión por cada requisito, estados y seguimiento al mover nodos.
- Scroll horizontal, generación de nuevas tarjetas, reconstrucción sin duplicados y conexiones entre categorías.
- Desbloqueo con coste después de generar y reconstruir tarjetas, sin perder eventos ni duplicar cobros.

El antiguo validador del terminal comprobaba las pruebas de compra, creación del módulo, saldo, estados, tabs y cierre. También renderiza el árbol real a 1920×1080 y 1280×1024. Las imágenes `tech-tree-fixture-*` corresponden a un grafo sintético de prueba, no a cambios en la progresión real.

Validado en Unity 6000.6.0f1: ambas suites de integración completadas, capturas del árbol real revisadas a dos resoluciones y grafo sintético de cinco tiers revisado en ambos extremos del scroll. Estas comprobaciones se ejecutan en copias temporales del editor; no sustituyen una sesión manual de juego.
