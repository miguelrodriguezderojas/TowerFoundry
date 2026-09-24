# Armory: catálogo dinámico de armas FPS

> Las herramientas de generación y validación del editor se retiraron. Editar la UI en la escena y sus prefabs; ver [mantenimiento de interfaces](../UI.md). Las capturas y pruebas descritas abajo son históricas.

La escena `Assets/Scenes/GameScene.unity` referencia un único prefab
`Assets/Prefabs/UI/Armory/WeaponCard.prefab` y el contenedor de la cuadrícula.
No contiene tarjetas de armas manuales. Para añadir un arma basta con crear
su `WeaponTechTreeItemDefinition`, asignarle la definición y los prerrequisitos,
y añadir el nodo a `WeaponTechTreeDefinition.Items`.

`ArmoryUI` genera una tarjeta por nodo registrado cuando el árbol se configura.
Escucha `OnInstanceChanged`, `OnTreeConfigured` y `OnWeaponUnlocked`, incluso
con el panel cerrado. Un desbloqueo refresca todas las dependencias sin recrear
las tarjetas; reconfigurar el árbol reconstruye el catálogo. No consulta el
progreso mediante `Update()`.

`HandWeaponCard` es el componente del prefab `WeaponCard`. Recibe el nodo y
consulta `GetItemState` y `GetMissingPrerequisites` del manager. Las reglas
siguen en `WeaponTechTreeProgress`, compartidas con `ResearchConsole`:

- **LOCKED**, rojo: muestra los nombres de los prerrequisitos todavía pendientes.
- **BLUEPRINT REQUIRED**, azul: todos los requisitos están cumplidos; indica
  que el plano puede obtenerse mediante Research Console.
- **UNLOCKED**, verde/ámbar según disponibilidad: muestra precio y permite
  comprar y equipar, o seleccionar una instancia ya poseída sin cobrar.
  El arma en mano muestra **EQUIPPED**. Las armas bloqueadas conservan icono
  y nombre, ocultan el precio y no permiten acciones.

La selección de armas poseídas usa `PlayerInventory.TryEquipItem`; si hay
varias copias, se prioriza la que está en mano. Equipar no requiere saldo ni
espacio libre. El inventario y el saldo actualizan la UI mediante eventos
mientras está abierta. Comprar conserva la interfaz abierta.

La munición sigue siendo individual por instancia. `EquippedWeaponCard`
escucha `OnWeaponUpdated`; comprar un cargador añade munición a la reserva,
refresca esa tarjeta y muestra `MAGAZINE ADDED`. No cambia la capacidad del
cargador ni la munición de otras copias.

## Validación

El validador retirado comprobaba en una escena aislada: catálogo completo, inicialización
tardía, incorporación de un nodo nuevo, requisitos múltiples, selección real
de investigación con la armería cerrada, estados visuales, reapertura sin
duplicados, saldo/inventario lleno, propiedad/equipado, cargadores por instancia,
desuscripciones y encaje en 1920×1080, 1280×1024 y 1280×720.

Editar el diseño en la escena y los prefabs WeaponCard y EquippedWeaponCard. Las capturas existentes contienen datos históricos de prueba.

También se verificó en Play Mode con los botones reales: compra y débito,
equipado inmediato, bloqueo de compras sin plano, transición tras desbloqueo,
selección de un arma poseída con saldo cero sin duplicarla ni alterar su munición,
compra de cargadores por instancia y tres reaperturas sin duplicar el catálogo.
Se salió de Play Mode descartando el saldo, inventario y desbloqueos de prueba.
