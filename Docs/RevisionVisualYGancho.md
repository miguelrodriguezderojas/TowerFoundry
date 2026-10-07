# Tower Foundry: revisión visual y de la mecánica modular

Fecha: 7 de octubre de 2026.

## Alcance y conclusión

Revisión de GameScene en el editor conectado, captura actual de Scene View, configuración de renderizado, 20 ModuleDefinition y código de construcción, combate, efectos, baterías, desgaste y progresión. Las interfaces se evaluaron mediante su código y capturas documentadas de septiembre; esas imágenes no equivalen a una comprobación de todas las pantallas actuales. No se inició Play Mode ni se evaluaron el equilibrio, el sonido escuchado o el rendimiento de una partida. No se modificaron escenas, prefabs ni scripts del juego.

La base tiene contenido y sistemas suficientes para una demo. La percepción de prototipo viene principalmente de la composición del escenario, la jerarquía de iluminación, la presentación desigual de los recursos y la dificultad de reconocer la personalidad de una construcción. El gancho modular pierde fuerza porque los efectos especiales están asociados al arma, mientras que bases y estructuras aportan principalmente valores numéricos.

La dirección recomendada es una fundición defensiva de ciencia ficción: ingeniería física de torretas, efectos combinables y cambios de configuración ante amenazas. El mundo, la interfaz y el combate deberían comunicar esa misma idea.

## Hallazgos verificables

| Evidencia | Implicación |
| --- | --- |
| GameScene abierta, fuera de Play Mode, con 40 componentes Turret y ningún Enemy activo. | Hay una estructura amplia de puestos defensivos, pero la captura no permite juzgar la lectura de una batalla. |
| El perímetro actual utiliza grandes rocas estilizadas, distintas del terreno de las capturas históricas de output/terrain-review. | El escenario ya ha mejorado su coherencia; no procede diagnosticarlo usando únicamente aquellas capturas. |
| La captura actual presenta una base repetitiva, mucho suelo abierto, iluminación oscura y pocos hitos en los accesos. | El entorno todavía carece de una composición que explique su función y establezca un foco. |
| El render pipeline activo es Web_RPAsset: RenderScale 0.8, MSAA 1; Main Camera tiene antialiasing None. | Conviene revisar la nitidez del perfil de presentación. La captura de Scene View no prueba por sí misma el resultado exacto de Game View o una build. |
| Global Volume utiliza SampleSceneProfile: bloom, tonemapping, ajustes de color, viñeta, grano y aberración cromática. | El proyecto ya tiene postprocesado. Añadir más efectos no resuelve por sí solo la iluminación o los materiales. |
| 20 definiciones: 2 bases, 3 estructuras, 3 baterías y 12 armas. | Hay suficiente catálogo para trabajar la identidad y la profundidad antes de ampliar contenido. |
| Efectos configurados: ácido = DoT; nitrógeno = Slow; EMP = Stun. Bases, estructuras y baterías no aportan hitEffects. | Los efectos existen, pero en el catálogo actual se eligen principalmente cambiando de arma. |
| BurstFireBattery cambia el patrón mediante ráfagas y pausas. | Es un ejemplo existente de módulo que cambia el comportamiento y debería tener más protagonismo visual. |
| TurretCombatCapabilities agrega capacidades desde todos los módulos montados. | La arquitectura ya permite que una pieza distinta del arma aporte efectos; los nuevos anclajes, interfaz y presentación requieren trabajo adicional. |
| Los efectos se deduplican por HitEffectType: DoT, Slow, Stun. | Un sistema elemental más amplio necesitará distinguir estados semánticos, no solo reutilizar estas tres categorías. |
| EnemyHealth acumula DoT de impactos independientes. | Una ametralladora con ácido necesitaría revisar acumulación y límites para evitar una combinación dominante. |
| Desmontar una pieza desmonta también sus descendientes y conserva las instancias y su desgaste. | Hay una base para reutilizar piezas; el cambio rápido de arma o cartucho debe evitar obligar a reconstruir toda la torre. |

## Dirección visual recomendada

Fundición industrial en un cañón alienígena, con formas estilizadas, metal pintado y señales funcionales. Paleta propuesta: grafito y acero para estructura, cian para sistemas aliados, ámbar para fabricación/energía y colores reservados para los efectos de combate. El rojo debe indicar amenaza o indisponibilidad con claridad; los muchos puestos bloqueados no deberían dominar permanentemente la imagen.

### 1. Composición y propósito del escenario

- Crear un foco central reconocible: reactor, horno o máquina de fabricación. Puede ser inicialmente escenografía; no requiere añadir una economía de producción.
- Diseñar un acceso de ataque completo con primer plano, zona de combate y fondo. Introducir una silueta distintiva y concentrar detalles en áreas relevantes.
- Integrar los puestos con conducciones, raíles de servicio, señalización, apoyos y conexiones al núcleo. La base debe parecer construida para operar esas torretas.
- Dar una identidad visual a cada dirección: derrumbe, túnel, ruina industrial, etc. Primero probar un único sector, conservando espacio para ver enemigos y líneas de tiro.
- Mantener áreas vacías deliberadas para el combate; concentrar decoración en bordes y vistas importantes en vez de repartir objetos uniformemente.

### 2. Iluminación y materiales

- Mantener la noche si se desea, pero elevar la legibilidad de siluetas. Separar luz ambiental fría, luz funcional de fabricación y acentos de combate.
- Revisar exposición y contraste junto a la luz principal, en lugar de aclarar exclusivamente las emisiones.
- Unificar rugosidad, escala de texturas, intensidad de emisiones y nivel de detalle entre edificios, torretas, rocas, herramientas y suelo.
- Sustituir los grandes planos de suelo uniforme por zonas de servicio, tierra compactada y transiciones controladas.
- Comprobar iluminación indirecta y reflejos de la maquinaria. URP dispone de probes y herramientas de iluminación suficientes para esta dirección; no es necesario cambiar de pipeline.
- Probar un perfil de presentación nítido: escala 1 y antialiasing adecuado, con mediciones en la plataforma objetivo. Si Web es el destino real, verificar la mejora allí antes de adoptar opciones costosas.
- Reducir grano y aberración cromática como prueba comparativa. No existe evidencia de que quitarlos por sí solos resuelva el aspecto actual.

### 3. Las torretas como protagonistas

Cada módulo importante debería ser reconocible por forma, movimiento y efecto. Una batería de ráfagas puede mostrar carga y descarga; una pieza criogénica, depósitos y condensación; una explosiva, un mecanismo pesado y retroceso. Mantener colores de estado independientes de los colores de munición.

El montaje ya tiene partículas y sonido configurables. Conviene desarrollar una secuencia breve y consistente: anticipación de posición, encaje mecánico, confirmación y activación. Priorizar lectura del anclaje y resultado sobre exceso de partículas.

Revisar retroceso, animaciones, trazadoras, impactos, reacción del enemigo y sonido como un conjunto. Los recursos y pools existentes dan una base, pero la calidad perceptiva requiere observar y escuchar una partida.

### 4. Interfaces y presentación

Conservar el lenguaje industrial del menú y terminales. En las capturas documentadas, los iconos mezclan siluetas y fondos/estilos diferentes: normalizar un conjunto pequeño de iconos representativos antes de rehacer todo el catálogo.

Presentar primero el comportamiento: «dispersa criomunición en ráfagas», rol táctico y coste principal. Mantener estadísticas detalladas en inspección. Mostrar una vista del montaje y el efecto que cambia al instalar una pieza, además de diferencias numéricas.

La portada actual es una miniatura oscura donde la construcción modular apenas se reconoce. Preparar una composición legible con una torreta característica, un módulo visible y el resultado de su ataque. El menú también podría mostrar una construcción funcionando detrás de la interfaz cuando el sector ya esté pulido.

## Gancho recomendado: fabricar comportamientos y provocar reacciones

Frase de presentación propuesta:

> Construye torretas pieza a pieza, combina efectos y transforma la defensa antes de que la siguiente oleada la supere.

El objetivo es que el jugador imagine una máquina concreta y descubra qué hace la combinación. Una mejora de potencia es útil como progresión, pero ofrece menos material demostrable que un cambio de patrón, de impacto o de interacción entre torretas.

### Primera etapa: separar arma y efecto

Mantener bases, estructuras, armas y baterías. Prototipar un único anclaje opcional para un cartucho de efecto en una estructura de prueba, sin migrar inmediatamente todo el catálogo. Es una propuesta de diseño, no una capacidad actualmente implementada en la interfaz y los prefabs.

| Parte | Pregunta que responde |
| --- | --- |
| Base | ¿Dónde y cuánto puedo montar? |
| Estructura | ¿Qué movilidad, cobertura y anclajes tengo? |
| Arma | ¿Cómo se distribuyen los disparos? |
| Batería | ¿Cuándo y a qué ritmo dispara? |
| Cartucho de efecto propuesto | ¿Qué sucede al impactar? |

Tres construcciones iniciales propuestas:

| Construcción | Resultado visible | Decisión y límite |
| --- | --- | --- |
| Escopeta + criocartucho + batería de ráfagas | Abanico de proyectiles que ralentiza un frente de enemigos. | Control cercano a cambio de pausas y alcance limitado. El prototipo utiliza Slow; congelar de verdad sería otra implementación. |
| Francotirador + cartucho explosivo + alimentación lenta | Un impacto preciso con explosión alrededor del objetivo. | Resuelve grupos o blancos prioritarios, pero deja ventanas entre disparos. Requiere ajustar daño y radio propios. |
| Ametralladora + ácido + batería continua | Aplica daño persistente a varios objetivos mediante fuego sostenido. | Necesita límites de acumulación y consumo. Debe mostrar el estado del objetivo de forma legible. |

Las tres combinaciones son propuestas nuevas. La arquitectura de efectos puede reutilizarse, pero requieren piezas, configuración, equilibrio, feedback y pruebas de juego. Una batería de alimentación lenta o carga especial tampoco debe confundirse con contenido ya existente.

### Segunda etapa: una reacción entre construcciones

Probar una sola reacción deliberada, por ejemplo: una torreta aplica frío suficiente para volver frágil al enemigo y una explosión posterior produce una fragmentación visible. Esto exige un estado nuevo, umbrales, consumo del estado y límites para los impactos secundarios.

El criterio es que la secuencia se entienda sin abrir estadísticas: preparación, señal visible en el enemigo y consecuencia clara. Solo ampliar a conducción eléctrica, ignición u otras reacciones si esa primera secuencia mejora la toma de decisiones.

No conviene empezar con docenas de combinaciones ocultas ni con un lenguaje de programación para torretas. La legibilidad de una demo breve tiene prioridad.

### Papel del jugador y progresión

- Aprovechar que el jugador está físicamente en la base: instalar, recuperar y trasladar piezas debe ser una acción satisfactoria.
- Hacer rápidas las sustituciones de arma/cartucho y comunicar incompatibilidades antes del montaje.
- Revelar amenazas de la siguiente oleada para que la reconstrucción responda a una decisión, no al azar.
- Ofrecer al menos una pareja de piezas compatible en las primeras recompensas de la demo. Investigación y recompensas ya dan un soporte para presentar opciones, pero el catálogo actual no garantiza estas combinaciones.
- Enseñar la primera construcción transformadora en los primeros minutos. Fabricación, laboratorio, inventario, reparación y armamento pueden introducirse gradualmente.
- Tratar el desgaste como un coste de decisiones potentes, no como una lista de reparaciones repetidas. Su comportamiento actual se basa en desgaste por disparo; una sobrecarga voluntaria requeriría diseño adicional.

Otros ganchos posibles son recuperar tecnología de enemigos o sobrecargar defensas manualmente. Los dejaría para después: el primero amplía economía y fabricación; el segundo puede servir como complemento, pero ofrece menos variedad que la recombinación de módulos.

## Orden de trabajo y criterios de aceptación

| Orden | Entrega | Coste relativo | Comprobación |
| --- | --- | --- | --- |
| 1 | Un sector con iluminación, materiales y perfil de render coherentes. | Medio | Comparar las mismas vistas antes/después en Game View y build. Reconocer base, acceso y puestos sin depender de emisiones extremas. |
| 2 | Una torreta con montaje y disparo pulidos. | Medio | Reconocer batería y arma por movimiento, silueta y sonido. Ver el impacto sin perder de vista al enemigo. |
| 3 | Tres combinaciones mediante un cartucho experimental. | Medio-alto | Cada construcción debe resolver un problema distinto y admitir al menos una alternativa razonable. |
| 4 | Una reacción entre dos torretas. | Alto | Un observador debe describir causa y consecuencia tras ver la secuencia. Si no la entiende, mejorar señales antes de añadir más reacciones. |
| 5 | Demo breve, portada y vídeo de 20–30 segundos con gameplay real. | Medio | Mostrar montaje, cambio de comportamiento y resultado. Enseñar el juego en movimiento y con una configuración real reproducible. |

El coste es una comparación de alcance, no una estimación temporal. Harían falta una partida observada y objetivos de plataforma/rendimiento para estimar producción.

Una primera demo podría limitarse a un sector, unas pocas oleadas, tres construcciones y una reacción. Con observadores nuevos, comprobar si identifican la mecánica principal, entienden por qué cambiar una pieza y recuerdan una construcción por su comportamiento.

## Archivos clave y referencias

- `Assets/Scripts/Modules/ModuleDefinition.cs`: definición y contribuciones de piezas.
- `Assets/Scripts/Turrets/ModuleSlot.cs`, `TurretBuilder.cs`: anclajes, compatibilidad y desmontaje.
- `Assets/Scripts/Turrets/TurretCombatCapabilities.cs`: agregación y deduplicación de efectos.
- `Assets/Scripts/Modules/Batteries/BurstFireBattery.cs`: ejemplo de cambio de comportamiento existente.
- `Assets/Scripts/Projectiles/HitEffect.cs`: las tres categorías de efecto actuales.
- `Assets/Scripts/Enemies/EnemyHealth.cs`: daño persistente y acumulación.
- `Assets/Settings/Web_RPAsset.asset`, `SampleSceneProfile.asset`: configuración visual observada.
- `Docs/UI.md`: situación de mantenimiento y límites de las capturas históricas.
- `output/design-review/current-scene.png`: captura actual utilizada en la revisión; Scene View, sin partida en curso.

Documentación primaria consultada: [iluminación en URP](https://docs.unity.com/en-us/engine/6000.0/manual/lighting-overview/lighting) y [Reflection Probes en URP](https://docs.unity.com/en-us/engine/6000.5/manual/lighting-overview/lighting/reflection-probes/introduction).
