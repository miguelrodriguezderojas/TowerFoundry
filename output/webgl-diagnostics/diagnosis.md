# Diagnóstico de memoria WebGL

Build examinada: `D:/TowerFoundryResources/Builds/WebGL2`.

## Hallazgo confirmado

La carga de GameScene reproduce localmente el mismo OOM y las mismas direcciones
WebAssembly que las capturas de la build de itch.io.

Un registro añadido únicamente al framework servido por el servidor de diagnóstico
capturó estos valores antes del abort:

```json
{"requestedBytes":2211188736,"currentBytes":2043412480,"maxBytes":2147418112}
```

Esto corresponde a una solicitud de tamaño total de heap de 2108.75 MiB, con
1948.75 MiB ya reservados y un máximo compilado de 2047.9375 MiB. La solicitud
supera el máximo; no es un fallo al iniciar con 32 MiB.

## Localización de la reserva

Se volvió a enlazar el código ya compilado hacia una salida separada para generar
un mapa de símbolos. El wasm resultante tiene el mismo SHA256 que el wasm original:
`87C03767CA0FB4A0496C8D460A4AED96C927BBF2841D91465C60C26877FEAE88`.

Pila relevante, desde la carga de escena hasta el fallo:

```text
LoadSceneOperation::Perform
PersistentManager::LoadFileCompletelyThreaded
SerializedFile::ReadObject
Shader::VirtualRedirectTransfer
ShaderBinaryData::SetData
core::vector<unsigned char>::resize_buffer_nocheck
malloc_internal
MimallocAllocator::Allocate
MemoryManager::VirtualAllocator::ReserveMemoryBlock
sbrk
_emscripten_resize_heap
abortOnCannotGrowMemory
```

La reserva que dispara el OOM ocurre al cargar los datos binarios de un shader.
Esto no identifica el shader exacto ni atribuye toda la memoria previa a shaders.
Los errores posteriores de acceso fuera de límites aparecen después del OOM.

## Coste y configuración observados

- Assets empaquetados: 227172453 bytes (~216.65 MiB).
- URP/Lit: 75622220 bytes (~72.12 MiB).
- TerrainLit, TerrainLitAdd y TerrainLitBase: 26550348 bytes (~25.32 MiB).
- Mobile y PC están incluidos como niveles de Quality para WebGL.
- El Render Pipeline predeterminado de Graphics es PC_RPAsset.
- PC_Renderer usa Forward+ y SSAO; las diferencias con Mobile mantienen variantes
  de características de ambos perfiles en la build.
- Strip Unused Variants de URP ya está activado.

## Próxima corrección propuesta

Usar un perfil URP específico para WebGL y excluir el nivel PC de la plataforma
WebGL. Tener en cuenta que Unity también analiza el pipeline predeterminado de
Graphics: excluir un nivel de Quality por sí solo puede no excluir ese asset.
Reducir las características del pipeline web y reconstruir para comparar el tamaño
de los shaders y repetir la prueba de carga.

Referencias:
- https://docs.unity.com/en-us/engine/6000.0/manual/materials-and-shaders/built-in/shaders-in-universalrp/shader-stripping
- https://docs.unity3d.com/6000.0/Documentation/Manual/webgl-memory.html

No se han cambiado escenas, texturas, scripts de juego ni Player Settings durante
este diagnóstico. El servidor y los archivos instrumentados están en output,
separados de la build original.
