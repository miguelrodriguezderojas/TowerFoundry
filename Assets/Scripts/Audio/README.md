# Reusable audio

Create assets with **Assets > Create > Audio > Sound Definition**. Assign clips and an output group from `Assets/Audio/GameAudio.mixer`.

```csharp
AudioManager.Instance.Play(soundDefinition);
AudioManager.Instance.Play(soundDefinition, transform.position);
AudioManager.Instance.Play(soundDefinition, transform);

AudioHandle handle = AudioManager.Instance.PlayLoop(soundDefinition, transform);
handle.Stop(); // Safe to repeat, including after the source has been reused.
```

All `Play` and `PlayLoop` overloads return an `AudioHandle`; its `IsPlaying` property reports whether the playback is still owned by the manager. A default handle is harmless. `PlayLoop` also accepts a world position or just a definition.

Spatial behavior always comes from the definition: turn `spatial` off for 2D audio. A spatial sound without an origin plays at world zero. `Play` honors the definition's `loop` flag; `PlayLoop` forces looping. Retain a handle for any persistent sound. Attached sounds are stopped and released when their target is destroyed.

`GameScene` contains the persistent singleton and its `AudioPool` child. The pool creates 24 sources in `Awake`, expands on demand, and keeps sources beneath that child while following targets. One-shots return automatically; stopped sources are cleared and disabled. Disabling the manager stops all active sounds. Listener pause retains active sounds until playback resumes.

Mixer groups:

```text
Master
├── Music
├── SFX
│   ├── Player
│   ├── Weapons
│   ├── Turrets
│   ├── Enemies
│   └── Environment
├── UI
└── Ambience
```

The runtime system has no gameplay dependencies. No sound definitions or gameplay integrations are included.
