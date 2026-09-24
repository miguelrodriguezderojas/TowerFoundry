# Research Console

> Las herramientas de generación y validación del editor se retiraron. Editar la UI en la escena y sus prefabs; ver [mantenimiento de interfaces](../UI.md). Las capturas y pruebas descritas abajo son históricas.

Implementado en `GameScene`: el objeto de interacción `ResearchConsole` abre la UI y el objeto independiente `ResearchUnlockManager` conserva la oportunidad pagada.

## Configuración

- Seleccionar `ResearchUnlockManager` en la escena y editar **Research Price** (250 por defecto). Sus cuatro referencias apuntan a la economía, armas, módulos y torretas de la escena.
- La economía es `PlayerEconomy.CanAfford/TrySpend`, igual que las compras actuales: utiliza primero saldo global y después los contenedores del jugador.
- Las tres tarjetas son instancias de `Assets/Prefabs/UI/Research/ResearchUnlockCard.prefab`. La UI está guardada bajo el Canvas existente, con paneles de compra y selección y referencias serializadas.
- Las definiciones `Tier1Turret`, `Tier2Turret` y `Tier3Turret` usan los valores 1, 2 y 3 del enum actual. Sus valores antiguos 0, 1 y 2 impedían aplicar correctamente los requisitos.

## Comportamiento y responsabilidades

`ResearchUnlockManager` consulta `WeaponTechTreeManager.GetAvailableLockedWeapons`, `TechTreeManager.GetAvailableUnlocks` y `TurretManager.GetAvailableBlockedTurrets`. Los requisitos siguen perteneciendo a cada fuente. Investigación utiliza `TryUnlockAvailableItem` para validar antes de desbloquear. El Workbench solo fabrica módulos ya desbloqueados: los bloqueados no admiten clics ni cobros e indican que deben investigarse en Research Console.

El muestreo se realiza sin reemplazo sobre el pool completo. Cada arma y módulo tiene probabilidad 1/N en cada extracción. Las torretas tienen una probabilidad conjunta igual a su proporción del pool; dentro de ese grupo `TurretManager.SelectBlockedTurret` aplica los pesos existentes por tier, recalculados sobre las torretas restantes. No existen cuotas por categoría. Con pesos de todos los tiers a cero se elige un tier uniformemente.

Las consultas de torretas no cambian su estado ni orientación. Las tarjetas muestran la planta (`turretFloor`), las direcciones configuradas en cada torreta (`GetSpawnDirections`) y la posición X/Z. Las direcciones no se deducen de la rotación: se muestran sin duplicados; `Everything` aparece como `All directions` y una lista vacía como `Not specified`. El manager conserva sus reglas de selección existentes.

Los IDs identifican el objeto real, se generan una sola vez por manager y permanecen estables durante su vida. Las opciones y su orden viven fuera de la UI. Cerrar, reabrir, cambiar de ventana o desactivar la UI no regenera ni consume la oportunidad. Esta persistencia es de sesión: no añade guardado en disco ni restauración tras recargar la escena.

La única operación que consume la oportunidad es una selección válida. Un ID ajeno, un doble clic o una opción que ya no se puede desbloquear no cobra ni elimina las alternativas. Una oferta completamente invalidada por otro sistema permanece pendiente; no se reembolsa ni se vuelve a sortear automáticamente.

Los cambios de saldo, árboles, torretas y oportunidad actualizan la UI mediante eventos. No se ha añadido polling de investigación en `Update`.

## Validación

El validador retirado ejecutaba pruebas aisladas y generaba las capturas históricas de esta carpeta:

- Pago único, saldo insuficiente, llamada reentrante durante el cobro, compra bloqueada mientras hay una oportunidad.
- Tres opciones únicas; ofertas de solo armas, solo módulos y solo torretas; pools de una, dos y cero opciones.
- Dependencias de armas/módulos, requisitos de tiers, pesos de tiers y consultas sin efectos secundarios.
- ID ajeno, doble selección, selección obsoleta y desbloqueo de un solo elemento.
- Callbacks reales de botones, cambios de saldo por eventos y cierre/reapertura conservando los mismos objetos e IDs.
- Renderizado y comprobación de recortes/desbordamiento de texto a 1920×1080, 1280×720 y 1280×1024.

También se probó en Play Mode con los sistemas reales de `GameScene`: interacción, compra, cierre, reapertura y selección desde la tarjeta. La prueba se realiza sin guardar cambios de economía o progreso de la partida.

La UI y sus referencias se editan directamente en GameScene y ResearchUnlockCard.prefab.
