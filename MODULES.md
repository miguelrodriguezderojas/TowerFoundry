# Módulos reutilizables

Cada `ModuleDefinition` referencia un único `modulePrefab`, ubicado en
`Assets/Prefabs/WorldModules`. Los prefabs conservan sus GUID anteriores para
mantener las referencias de la tienda y de las escenas.

El objeto raíz contiene:

- `ModuleInstance`: definición, `currentWear` (0–100), estado y torreta actual.
- `WorldModule`: interacción, inventario y previsualización.
- Una especialización de `BuiltModule`: anclajes y comportamiento de combate.
- `Rigidbody`: dinámico en el mundo y cinemático durante el transporte/montaje.

Las representaciones transportable y montada son hijos del mismo prefab. Las
listas `worldObjects` y `builtObjects` de `ModuleInstance` controlan su visibilidad.
El desgaste se inicializa al crear la instancia y sólo cambia por desgaste o
reparación; las transiciones no lo reinician.

`Turret.TryBuildModule(WorldModule)` transfiere la instancia equipada al anclaje.
`Turret.RemoveModule(BuiltModule)` desmonta primero sus hijos y guarda las piezas
en los huecos libres del inventario, conservando su desgaste. Las piezas que no
caben quedan en el mundo para recogerlas. En el panel de la torreta, pulsa el
icono de una pieza para desmontarla. El objeto seleccionado en la mano se mantiene.

Las estadísticas compartidas permanecen en `StatContribution`.
`ModuleStatContribution` asocia esos datos con cada instancia durante el juego;
las previsualizaciones usan el desgaste real de la pieza equipada.

Validación reproducible: `Tools > Tower Foundry > Validate module lifecycle`.
Comprueba los prefabs y el ciclo de montaje, desmontaje y transferencia en una
escena temporal, además de las estadísticas independientes y la reparación.
El resultado se escribe en `unity-module-validation-result.log`.

Validado con Unity 6000.6.0f1: 20 prefabs, transferencia de una pieza al 63 %,
desmontaje recursivo, estadísticas y previsualizaciones independientes,
reparación y límites del desgaste.
