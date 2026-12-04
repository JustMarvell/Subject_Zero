# Core (`Scripts/Core`)

## StateMachine / IState
**Purpose:** the shared state machine used by the Player and Enemy. `ChangeState` calls `Exit()` on the old state and `Enter()` on the new one, then fires `OnStateChanged`.
**Setup:** no setup. To add a state, create a class that implements `IState` (`Enter/Tick/FixedTick/Exit`) and call `ChangeState`.
**Notes:** `ChangeState(null)` is valid and is used to force a state to re-enter.

## GameManager
**Purpose:** zone loading, spawning, checkpoints and the entity's zone activation.
**Requires:** references to Player, Entity (EnemyController) and TelemetryManager. Needs `LoadingScreenController` and `MusicController`.
**Setup:**
1. Put it in Bootstrap and assign `player`, `entity`, `telemetryManager`.
2. Set `firstZoneScene` (default `Zone1_Reception`) and `firstSpawnPointId` (`ZoneStart`).
**Notes:**
- `OnZoneLoaded` moves the player to the matching `SpawnPoint`, sets the checkpoint, and finds the zone's `PatrolRoute`.
- **A zone with a `PatrolRoute` activates the monster and enables telemetry and DDA. A zone without one does neither.**
- It sets `FlashlightRelevant` to true if the zone has a `ZoneLightingController` or `RandomFlickerController`.
- `FindZonePatrolRoute` takes the first route it finds, so use only one per zone.
- Use `TransitionToZone(scene, spawnId)` (via `ZoneExitTrigger`) to move between zones. The old zone unloads first.

## LoadingScreenController
**Purpose:** the only place that loads scenes. `LoadSceneSingle` replaces everything. `LoadSceneAdditive` unloads the old zone and loads a new one.
**Requires:** `loadingCanvasRoot` (GameObject) and an optional `progressBar` (Slider).
**Setup:** it persists across scenes, and the canvas starts hidden. Don't call `SceneManager` directly elsewhere.

## PauseController
**Purpose:** Esc pause menu. It sets `timeScale` to 0, pauses audio and unlocks the cursor.
**Requires:** `PlayerInputReader`, `pauseCanvasRoot`, `settingsPanel`.
**Setup:** wire the buttons: **Resume** → `OnResumeButton`, **Settings** → `OnSettingsButton`, **Quit** → `OnQuitToMainMenuButton`.
**Notes:** it won't open while caught, on the end screen or while a document is open (Esc closes the document instead). Quitting uploads telemetry.

## CaughtSequenceController
**Purpose:** the jumpscare after a catch: freezes the monster, snaps the player to face it, then shows the caught menu.
**Requires:** Player, `PlayerCameraController`, `caughtMenuRoot`, optional `jumpscareSfx`.
**Setup:** assign the references, and wire **Retry** → `OnRetryButton` and **Quit** → `OnQuitButton`.
**Notes:** Retry respawns at the last checkpoint and reactivates the monster. Tune `faceDistance`, `eyeHeightOffset` and `sequenceDelay`. It is triggered by `EnemyController.TriggerCatch`.

## GameCompleteController
**Purpose:** the end screen: stops audio, locks the player, freezes time, shows stats and uploads telemetry.
**Requires:** Player, camera controller, Entity, TelemetryManager, `completeMenuRoot`, `statsText` (TMP).
**Setup:** wire **Play Again** → `OnPlayAgainButton` and **Quit** → `OnQuitButton`. Trigger it with a `GameCompleteTrigger`.
**Notes:** stats read counts from `TelemetryManager`, so clearing its lists would break them.

## SettingsManager
**Purpose:** the single source of truth for settings, saved in `PlayerPrefs`.
**Requires:** `AudioManager`, and an AudioMixer with exposed parameters **`MasterVolume`, `MusicVolume`, `SFXVolume`, `AmbienceVolume`**.
**Setup:** one per scene that needs it. Read by the camera (sensitivity, invert Y) and `AdaptiveVSyncController`.

## AdaptiveVSyncController
**Purpose:** approximates adaptive VSync. VSync stays on while FPS keeps up with the refresh rate and goes off when it drops.
**Setup:** add to any persistent object. It only runs when VSync Mode is **Adaptive** in settings.