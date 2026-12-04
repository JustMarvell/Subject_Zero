# SubjectZero: Script Docs

How-to guides for setting up every script in `Assets/_Project/Scripts`. Each script has: **Purpose / Requires / Setup / Notes**.

| File | Covers |
|---|---|
| [01_Core](01_Core.md) | GameManager, scene loading, pause, caught/complete, settings, state machine |
| [02_Input_Camera_Audio](02_Input_Camera_Audio.md) | Input reader, camera, AudioManager, MusicController |
| [03_Player](03_Player.md) | Controller, stance, flashlight, throw, barricades, breath, stun |
| [04_Enemy](04_Enemy.md) | EnemyController, states, perception, patrol, audio, Mimic |
| [05_Interaction_Story](05_Interaction_Story.md) | Interactor, doors, pickups, documents, audio logs |
| [06_World](06_World.md) | Triggers, lights, scares, spawn director, level randomizer |
| [07_Telemetry_DDA](07_Telemetry_DDA.md) | Telemetry, stress score, DDA, ML pipeline |
| [08_UI_Cutscene](08_UI_Cutscene.md) | HUD, menus, document reader, cutscene |

## Conventions
- The player object is tagged **`Player`**. Every trigger uses `CompareTag("Player")`.
- `Instance` singletons: one per scene. A duplicate destroys itself.
- Configs are ScriptableObjects (*Create > SubjectZero > ...*). Runtime systems read them and never edit them. DDA uses the enemy's `Current*` values.
- Most references are `[SerializeField]`. If a script does nothing, check for an empty Inspector slot first.
- Trigger scripts call `Reset()` to turn on **Is Trigger** when first added. Check it if you copy objects around.
- Vision, occlusion and sight masks should include walls and doors only. Exclude the Player and Enemy layers.

## Scene checklist
**Bootstrap scene** (persists; zones load additively on top):
Player (+ its components), Entity (enemy + NavMeshAgent), GameManager, TelemetryManager, TelemetryUploader, AudioManager, MusicController, LoadingScreenController, SettingsManager, PauseController, CaughtSequenceController, GameCompleteController, DDAController, ScareDirector, and the HUD (interaction prompt, battery, subtitles, document reader, breath hint, fear feedback).

**Main Menu scene:** MainMenuController, settings panel, and an AudioManager. `AudioManager` is not `DontDestroyOnLoad`, so each scene that plays audio needs its own.

**Every zone scene (minimum):**
1. A `SpawnPoint` whose ID matches the `ZoneExitTrigger` that leads here.
2. Geometry with a baked NavMesh (if the monster is there).
3. One `PatrolRoute` **only if the monster should be active**. No route means no monster, no telemetry and no DDA.
4. `ZoneCheckpoint` trigger(s).
5. A `ZoneExitTrigger` or `GameCompleteTrigger`.
6. A `ZoneLightingController` or `RandomFlickerController` if the flashlight and battery HUD should be active.
7. The scene added to **Build Settings**, with its name matching the trigger's string exactly.

## Common gotchas
- **Adding a new input:** add the action to `PlayerControls.inputactions`, then add a field, a `FindAction` line and a property in `PlayerInputReader`.
- **Play Mode:** keep *Enter Play Mode Settings* on **Reload Domain and Scene**. Stale ScriptableObject state caused an input outage before.
- **Layers for interact colliders:** the `PlayerInteractor` mask must include the object's layer.