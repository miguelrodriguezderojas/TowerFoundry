# Armory: catálogo dinámico de armas FPS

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

Con GameScene abierta, fuera de Play Mode: **Tools > Tower Foundry > Validate
armory terminal**. Ejecuta comprobaciones en una escena de preview aislada y
genera las capturas de esta carpeta. Incluye catálogo completo, inicialización
tardía, incorporación de un nodo nuevo, requisitos múltiples, selección real
de investigación con la armería cerrada, estados visuales, reapertura sin
duplicados, saldo/inventario lleno, propiedad/equipado, cargadores por instancia,
desuscripciones y encaje en 1920×1080, 1280×1024 y 1280×720.

**Apply armory terminal design** conserva el catálogo dinámico al reaplicar
el diseño. Las capturas contienen datos de prueba, sin modificar las
definiciones de armas.

También se verificó en Play Mode con los botones reales: compra y débito,
equipado inmediato, bloqueo de compras sin plano, transición tras desbloqueo,
selección de un arma poseída con saldo cero sin duplicarla ni alterar su munición,
compra de cargadores por instancia y tres reaperturas sin duplicar el catálogo.
Se salió de Play Mode descartando el saldo, inventario y desbloqueos de prueba.
