# UI and Cutscene

## InteractionPromptUI
Shows `[E] <prompt>` for the focused interactable.
**Setup:** assign `interactor`, `promptRoot` (a GameObject toggled on and off) and `promptText` (TMP).

## TextDocumentController
**Purpose:** the paged document reader for `TextDocumentPickup`.
**Requires:** Player, `PlayerCameraController`, `PlayerInputReader`, `documentRoot`, `titleText`, `bodyText`, optional `pageIndicatorText`.
**Setup:** assign the references, and wire **Next** → `OnNextPage`, **Previous** → `OnPreviousPage`, **Close** → `Close`.
**Notes:** Esc closes it. Overflow is forced to *Page* in code. `ForceClose()` is used by the caught and end sequences.

## SubtitleUIController
Shows and hides a subtitle line. **Setup:** assign `subtitleRoot` and `subtitleText`. Used by `AudioLogPickup` and `BrotherVoiceTrigger`.

## BatteryHUDController
**Purpose:** battery fill bar, shown only when `FlashlightRelevant` is true.
**Setup:** assign `flashlight`, `fillImage` (Image type *Filled*) and `visualsRoot`.

## HoldBreathHintUI
**Purpose:** the "[SPACE] Hold Breath" hint.
**Setup:** an empty `HintRoot` with a TMP child. Put this script on a **separate** HUD object (not on `HintRoot`) and assign `breath` and `hintRoot`. `hintText` is optional.
**Notes:** it disables itself if the references are missing, and the mechanic still works.

## FearFeedbackController
**Purpose:** heartbeat, breathing and a pulsing vignette that intensify as the monster gets near.
**Setup:**
1. A full-screen **Image** (Raycast Target off, dark red, radial gradient with a transparent center) at the top of the HUD hierarchy.
2. Two AudioSources under the player (heartbeat loop, breathing loop): Loop on, Play On Awake off, Spatial Blend 0, SFX group.
3. Assign `player`, both sources and `vignette`.

**Notes:** tune `nearDistance` and `farDistance` to the zone. Distance is measured through walls.

## MainMenuController
**Setup:** assign `settingsPanel`. Wire **Play** → `OnPlayButton`, **Settings** → `OnSettingsButton`, **Quit** → `OnQuitButton`.
**Notes:** Play loads Bootstrap, then the first zone, then `IntroCutsceneController.Instance.Play()`. That call isn't null-guarded, so use `?.` if the intro object isn't in the scene.

## SettingsPanelController
**Setup:** assign the sliders, toggles and dropdowns, and wire each control's `OnValueChanged` to the matching `On...Changed` method. Wire the close button to `Close`.
**Notes:** the dropdown options are filled in code. Initial values are read from `SettingsManager` on enable.

## Cutscene (`Scripts/Cutscene`)
### CutsceneUIController
**Purpose:** black overlay, typed text and audio ducking.
**Setup:** `blackOverlay` (CanvasGroup), `typedText` (TMP), optional `typingSfx`. Methods: `FadeToBlack`, `FadeFromBlack`, `TypeText`, `DuckGameplayAudio`, `RestoreGameplayAudio`.

### IntroCutsceneController
**Purpose:** the intro log typing, lock sound and fade, called by **Timeline Signals**.
**Setup:** assign `director` (PlayableDirector), `logText`, typing speed, fade time and `lockOpenSfx`. Add a Signal Receiver and route the signals to `PlayTypedText`, `PlayLockOpenSfx` and `BeginFadeFromBlack`.

### CutscenePlayerLock
Parameterless `LockPlayer` and `UnlockPlayer` wrappers for Signal Receivers. Assign the player and camera controller.