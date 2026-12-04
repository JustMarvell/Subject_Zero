
# Input, Camera, Audio

## PlayerInputReader (`Scripts/Input`)
**Purpose:** a ScriptableObject that reads the `Player` action map and exposes polled properties (`MoveInput`, `SprintHeld`, `InteractPressedThisFrame`, ...).
**Requires:** `PlayerControls.inputactions`.
**Setup:**
1. *Create > SubjectZero > Input > Player Input Reader*.
2. Assign `inputActions` (PlayerControls) and keep `actionMapName` = `Player`.
3. Drag the same asset into every script that has an `inputReader` slot.

**Actions and keys:** Move WASD, Look mouse, Sprint LShift, Sneak LCtrl, Crouch C (toggle), Interact E, Flashlight F, Pause Esc, HoldBreath Space, Throw G, FlashFocus right mouse.
**Notes:** `PlayerController` calls `EnableInput/DisableInput`. To add an input, see the Index.

## PlayerCameraController (`Scripts/Camera`)
**Purpose:** first-person look. Yaw rotates the body and pitch rotates the camera pivot.
**Requires:** `inputReader`, `playerBody`, `cameraPivot`, `PlayerMovementConfig`.
**Setup:** add it to the Player (or the camera rig) and assign the four references.
**Notes:** sensitivity and invert-Y come from `SettingsManager`. `SetLocked(true)` freezes the look, which is used by cutscenes, documents and the caught sequence. `SetForcedPitch` is used for the jumpscare.

## AudioManager (`Scripts/Audio`)
**Purpose:** a pooled SFX player and named loop channels with fades.
**Requires:** an `AudioMixer` and an `sfxGroup` mixer group.
**Setup:** assign `mixer` and `sfxGroup`. `sfxPoolSize` defaults to 12.
**API:**
- `PlaySfx3D(clip, pos, vol)` and `PlaySfx2D(clip, vol)`.
- `PlayLoop(channel, clip, mixerGroup, volume, fade)`, `StopLoop`, `SetLoopVolume`.
- `SetMixerVolume01(param, 0..1)`.

**Channels in use:** `music`, `ambience`, `entity_tension`.
**Notes:** fades use unscaled time, so they work while paused. It is **not** persistent, so each scene needs one.

## MusicController
**Purpose:** picks the music per scene and reacts to the monster's state (alert, chase, lost) and to blackouts.
**Requires:** `musicGroup` and the clips: main menu, zone 1, and zone 2 patrol/alert/chase/lost.
**Setup:** put it in a persistent scene. `GameManager` calls `HandleZoneLoaded` and `MainMenuController` calls `HandleMainMenuLoaded`.
**Notes:**
- Any zone whose scene name doesn't contain `Zone1` uses the Zone 2 themes. Zone 3 needs its own clips and a branch if you want different music.
- After a blackout it stays tense until the lights return.
- Stun and Break states have no music handling.