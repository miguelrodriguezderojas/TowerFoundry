# Sistema de proyectiles y capacidades de combate

Los módulos aportan `hitTypes`, `hitEffects` y contribuciones numéricas a `TurretStats`. Las capacidades se reconstruyen al montar o retirar módulos; las previsualizaciones no intervienen. Cada capacidad se incluye una vez por tipo, aunque varios módulos la aporten.

`TurretWeaponStats` convierte las estadísticas finales en `WeaponFireStats`. `HandWeaponDefinition.fireStats` suministra el mismo contrato sin depender de torretas. `ProjectileShooter` copia valores y listas a `ProjectileRuntimeData` para cada proyectil emitido y utiliza un pool independiente del emisor. Los ScriptableObjects de comportamiento no contienen valores ofensivos ni estado por disparo.

## Configuración de módulos

- Añadir un asset `DirectHitType` o `ExplosiveHitType` a `ModuleDefinition.hitTypes`.
- Añadir assets `SlowEffect`, `StunEffect` o `DamageOverTimeEffect` a `hitEffects`.
- Añadir assets `StatContribution` con los valores deseados: `ExplosionDamage`, `ExplosionRadius`, `SlowAmount`, etc.
- Para explosiones se pueden reutilizar los assets de explosión migrados, que conservan sus VFX. Un nuevo asset de explosión permite asignar otro prefab visual.
- `ProjectileDefinition` solo conserva nombre, prefab del proyectil y prefab de impacto. Rigidbody, colliders y representación física permanecen en el prefab.

## Reglas

- Se ejecuta Direct antes de Explosive. Ambos pueden afectar al objetivo principal. Los efectos se aplican una vez por enemigo y ejecución de tipo; un enemigo puede recibirlos por ambos tipos.
- Los impactos válidos con daño inmediato cero también aplican estados, para conservar el arma de ácido. `None` o una lista vacía no seleccionan objetivos ni aplican estados.
- Las explosiones funcionan contra terreno y deduplican por Enemy, no por collider. La consulta no tiene el antiguo límite de 64 colliders.
- DoTDamage representa daño total durante DoTDuration. Los impactos independientes acumulan DoT. El último tick se limita a la duración restante.
- SlowAmount es la fracción de reducción de velocidad entre 0 y 1. Se aplica el slow activo más fuerte, conservando la expiración individual de cada aplicación.
- StunDuration inmoviliza; una nueva aplicación conserva la expiración más lejana. No se introduce StunAmount sin una semántica de juego definida.
- ProjectilePiercings indica objetivos adicionales: 0 consume el proyectil en el primer impacto. No se golpea varias veces al mismo Enemy por tener varios colliders.
- Range limita ahora el recorrido del proyectil y determina su duración como Range / ProjectileSpeed. Antes se usaba una duración independiente; este cambio alinea proyectiles, apuntado y VFX con el alcance final de la torreta.
- El pool crece si hace falta. Al retirar o destruir el emisor, las instancias activas terminan sus disparos antes de destruirse con el pool.
- Los receptores de daño siguen siendo Enemy. El núcleo no depende de WeaponBuiltModule, Turret, HandWeapon ni Player; ampliar los tipos de receptor es una tarea independiente.

## Migración realizada

`Tools/MigrateProjectileCombat.cjs` transfirió 12 módulos de arma y la definición de pistola, conservando los GUID de scripts de daño/explosión al convertirlos en HitTypes. Se retiraron los campos y assets ofensivos antiguos sin consumidores y los componentes ProjectilePool de los prefabs de arma.

Las nuevas contribuciones usan WearEffect.None para conservar los valores ofensivos anteriores. El desgaste puede habilitarse en cada contribución. Las estadísticas admiten decimales; los consumidores que necesitan enteros mantienen GetCurrentValue, y el combate usa GetCurrentFloatValue.

La pistola no tenía configuración de proyectil utilizable: ahora emplea el prefab de bala de ametralladora, daño 10, velocidad 50 y alcance 100, manteniendo su cadencia y cargador. No se han ampliado recarga ni modos de fuego pendientes.

## Compilación

La comprobación se limita a compilar Assembly-CSharp y Assembly-CSharp-Editor con las referencias de Unity instaladas. No se ejecutan escenas ni pruebas de comportamiento. Las copias temporales de los csproj en Temp/CombatCompile incorporan los archivos nuevos sin modificar los proyectos generados por Unity.
