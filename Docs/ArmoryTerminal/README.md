# Armory: terminal de armamento

Diseño aplicado a `Assets/Scenes/SampleScene.unity` y a los prefabs existentes
`WeaponCard.prefab` y `EquippedWeaponCard.prefab`. Se conservan sus GUID,
componentes y referencias de compra. Se reutilizan la fuente, la paleta, los
sprites técnicos y `WorkbenchTerminalFit` de Workbench.

El terminal de 1680 × 900 se ajusta al Canvas. El arsenal usa una cuadrícula
de dos columnas y la munición una lista vertical; ambas tienen viewport,
máscara, scroll y ajuste de contenido. El saldo aparece en la cabecera y los
botones muestran falta de fondos o inventario lleno. La munición baja se
indica en ámbar y la ausencia de munición en rojo. Las transiciones duran 0,12 s.

## Responsabilidades y flujo

- `Armory` sigue abriendo la UI, comprando armas y añadiendo cargadores.
  Comprar un arma sigue equipándola y cerrando la interfaz.
- `ArmoryUI` conserva las cuatro tarjetas del catálogo y consulta
  `PlayerInventory.GetInventoryWeapons()` al interactuar. Genera las tarjetas
  equipadas, escucha el saldo mientras la interfaz está visible y muestra
  el estado vacío y la cantidad de armas.
- `HandWeaponCard` conserva el evento de compra y añade información de
  modo de disparo, tamaño de cargador y disponibilidad.
- `EquippedWeaponCard` recibe una instancia concreta de `HandWeapon`.
  `RefreshAmmo()` muestra `GetAmmoInMagazine() / definition.magazineSize`
  y, por separado, `GetAmmoInReserve()` de esa misma instancia.
  Escucha `OnWeaponUpdated` y libera la suscripción al desactivarse.
- `HandWeapon.AddMagazine()` actualmente no emite `OnWeaponUpdated`.
  Tras confirmar el gasto y añadir la munición, `Armory` llama a
  `ArmoryUI.RefreshPurchasedAmmo(weapon)`: solo se refresca la tarjeta
  correspondiente y se muestra `MAGAZINE ADDED` durante 1,5 s de tiempo real.

No se modifica el inventario, el sistema económico ni la lógica de armas.
La reserva sigue siendo individual; la capacidad mostrada es la capacidad
real del cargador, no un máximo inventado para la reserva.

## Validación

En **Tools > Tower Foundry**:

- **Apply armory terminal design** reaplica el diseño y guarda la escena abierta.
- **Validate armory terminal** ejecuta las comprobaciones en una escena de
  preview aislada y genera las capturas de esta carpeta. Usar fuera de Play Mode.

Comprobado: referencias de escena y prefabs; inventario vacío y nueve armas;
dos instancias de la misma definición con munición independiente; débito y
actualización inmediata tras comprar cargador; conservación de las tarjetas;
eventos y desuscripción; saldo insuficiente y recuperación; scroll hasta el
último slot; cierre con X y fondo; encaje en 1920×1080, 1280×1024 y 1280×720.

También se ejecutó una comprobación en Play Mode con los botones reales:
compra de arma, débito, incorporación al inventario, equipamiento y cierre;
reapertura, compra de cargador, actualización del texto, cierre y reapertura
sin tarjetas duplicadas. Los raycasts alcanzaron los botones de compra y
cierre. Se salió de Play Mode, descartando el saldo e inventario de prueba.

Las capturas contienen datos de prueba, sin alterar definiciones de armas.
