# Interaction and Story

## IInteractable
**Purpose:** the interface for anything the player can use with E.
**Members:** `InteractionPrompt` (string), `CanInteract(player)`, `Interact(player)`.
**New interactable:** implement it, and give the object a **non-trigger collider**. The collider can be on a child object.

## PlayerInteractor
**Purpose:** raycasts from the camera each frame and fires `Interact` on E. It sends `OnFocusChanged` to the prompt UI.
**Requires:** Player, `PlayerInputReader`, `rayOrigin` (camera pivot).
**Setup:** assign the references. `interactRange` is 2.5 and `interactableMask` is the layers it can hit.
**Notes:** it ignores triggers, and is disabled while input is locked.

## Doors
### SimpleDoor
Open and close with a hinge rotation. Optional `hinge` (pivot child), `openAngle`, open and close clips.

### LockedDoor
**Purpose:** a door that needs a key.
**Setup:** `requiredItemId` (default `zone1_keycard`), optional `hinge` and `navObstacle`, clips.
**Notes:**
- It is also usable from inside its `LevelRoom`, so the player can't be trapped.
- `EntityOpen/EntityClose` bypass the lock for the monster.
- Add a `NavMeshObstacle` so a closed door blocks pathing.
- `LevelRandomizer` assigns locks via `SetLock`.

## Pickups
| Script | Setup | Effect |
|---|---|---|
| **KeycardPickup** | `itemId`, `displayName`, pickup clip | Adds the key to `PlayerKeyItems` |
| **BatteryPickup** | `chargeAmountSeconds` (60) | Recharges the flashlight and logs resource use |
| **ThrowablePickup** | `displayName`, clip | +1 throwable (needs `PlayerThrower` space) |
| **BarricadePickup** | clip | +1 barricade (needs `PlayerBarricades` space) |
| **SearchableContainer** | `openOffset` for drawers, `openRotation` for closet doors, `displayName` | Toggle open and closed |

All need a collider. Prompts show through `InteractionPromptUI`.

## Documents and logs
### TextDocumentPickup + TextDocumentData
**Setup:** *Create > SubjectZero > Story > Text Document Data* (title, body). Assign it to the pickup. The reader UI is `TextDocumentController`. It opens a paged document and locks the player.

### AudioLogPickup + AudioLogData
**Purpose:** play or stop an audio log with subtitles.
**Setup:** *Create > SubjectZero > Story > Audio Log Data* (title, clip, subtitle lines with start times). The pickup needs an **AudioSource** on the same object.
**Notes:** the monster hears a playing log within `audioLogHearingRange`. If the player is caught, the log fades out (`HandlePlayerCaughtFade`).

### NotePickup
A stub that only logs to the console. Use `TextDocumentPickup` instead.