# Recompensas de oleada

## Flujo y responsabilidades

- `HordeManager` registra las instancias que crea para la oleada. Solo retira esas instancias al recibir `EnemyManager.OnEnemyUnregistered`, el evento emitido por `EnemyHealth` al morir. Espera también a que terminen las acciones de spawn: los intervalos entre grupos no completan la oleada.
- `RoundRewardManager`, en el mismo objeto que `HordeManager`, genera tres resultados durante la preparación y los conserva. El cierre de cualquier consola no afecta a su estado. Una recompensa pendiente bloquea tanto el botón como el atajo y la API pública de inicio de oleada.
- `RoundReward` contiene los datos de presentación y el resultado concreto generado. Su callback de entrega conserva la cantidad o definición seleccionada. La UI no ejecuta lógica por tipo.
- `BaseConsoleUI.State` controla `WavePreparation`, `WaveActive` y `RewardSelection`. Terminar la oleada actualiza el estado y las tarjetas sin abrir la consola. El jugador accede a la selección al interactuar con `BaseConsole`, que usa `Player.OpenUI` para coordinar el cursor, el control del jugador y las otras interfaces. Si la consola ya está abierta, muestra directamente el nuevo estado.
- `RewardPreviewUI.Setup` y `RewardCardUI.Setup` reciben las mismas instancias. Solo las tarjetas tienen acciones de selección; sus listeners se limpian al reutilizarlas.
- Después de reclamar, se descartan las tres referencias y se prepara la próxima oleada. Tras la última se muestra `ALL WAVES COMPLETED` y no se permite otro inicio.

## Configuración

Seleccionar el objeto con `HordeManager` en `SampleScene` y editar su componente `RoundRewardManager`:

- `Minimum Coins` / `Maximum Coins`: rango inclusivo, predeterminado 200–500.
- `Research`: gestor existente de oportunidades de investigación.
- `Extra Weapons` / `Extra Modules`: definiciones adicionales fuera de los árboles tecnológicos. Todas las definiciones válidas de los árboles se incluyen sin consultar sus desbloqueos.

La selección sortea primero entre fuentes disponibles con igual peso por defecto y después entre sus resultados. Elimina identidades duplicadas en todo el grupo; monedas con importes distintos son resultados diferentes. Si una configuración extrema permite menos de tres resultados únicos (por ejemplo, solo monedas con un importe fijo), se repiten exclusivamente monedas para mantener tres opciones válidas y respetar el rango.

## Entrega

- Monedas: `PlayerEconomy.Add`, saldo global.
- Armas y módulos: `PlayerInventory.TryGrantItem`, sin cobro ni desbloqueo tecnológico. El prefab conserva su configuración y, en armas, su munición inicial. Con el inventario lleno, el objeto queda en el mundo junto al jugador y puede recogerse posteriormente.
- Plano: `ResearchUnlockManager.GrantFreeOpportunity`. `ResearchConsoleUI` muestra los créditos y `GenerateOpportunity` consume uno antes de cobrar. Conserva los créditos si no quedan tecnologías disponibles y no genera opciones desde BaseConsole.
- Reparación: `AttackableTargetManager.RestoreBaseToFullHealth` usa `AttackableTarget.RestoreToFullHealth` / `Repair`. `Belongs To Base` permite excluir otros objetivos. Los objetivos destruidos recuperan toda su vida máxima y ejecutan `Repair()` en cada elemento de su lista `destroyableTargets`. Los objetivos desactivados permanecen registrados para poder repararse, pero no pueden ser seleccionados por enemigos mientras estén inactivos.

La persistencia es durante la sesión de juego, incluida la apertura/cierre de interfaces. El proyecto no guarda estas oportunidades en disco ni entre partidas.

## Extensión

Implementar `IRoundRewardSource` y registrar la fuente con `RoundRewardManager.RegisterSource` antes de preparar la oleada. `Generate(waveIndex)` entrega resultados concretos y `Weight` determina su peso relativo. Cada resultado proporciona identidad de deduplicación, categoría, nombre, icono/fallback, resumen, descripción, detalles y callback de aplicación. El callback devuelve `false` si no puede entregar; en ese caso la oferta se conserva. El índice de oleada permite añadir restricciones, escalado, exclusividades o rareza dentro de cada fuente sin modificar las tarjetas.

## Interfaz y validación

La escena ya está conectada y los componentes visuales reutilizables están en `Assets/Prefabs/UI/BaseConsole/RewardCard.prefab` y `RewardPreview.prefab`.

Menús de Unity:

- `Tools > Tower Foundry > Apply wave reward interface`: vuelve a crear los paneles conservando las referencias de oleada existentes.
- `Tools > Tower Foundry > Render wave reward interface validation`: comprueba los textos y genera capturas en `Temp/WaveRewardValidation` a 1920×1080, 1280×720 y 1024×768.
- `Tools > Tower Foundry > Validate wave rewards in Play Mode`: ejecutar en una sesión nueva de Play Mode. Completa dos oleadas reales y prueba selección, continuidad, último enemigo, bloqueo, doble reclamación, los cinco tipos, inventario lleno y Research gratuito. Modifica exclusivamente el estado de esa sesión de pruebas; salir de Play Mode lo restaura.

### Resultado de la validación (15-09-2026)

Compilado y probado en Unity 6000.6.0f1. Pasan las pruebas de dos oleadas reales (incluida la última), identidad de las ofertas, cierre/reapertura, bloqueo y doble reclamación, los cinco tipos de recompensa, inventario lleno, exclusiones de reparación, investigación gratuita con saldo cero, catálogos vacíos y conservación de ofertas tras un fallo de entrega. Las vistas de preview y selección pasan la comprobación de texto en las tres resoluciones indicadas.

Capturas: [preview](WaveRewards/preview.png) · [selección](WaveRewards/selection.png).
