# Player (`Scripts/Character/Player`)

All of these live on the **Player** object (tag `Player`) unless noted.

## PlayerController
**Purpose:** movement (Idle/Locomotion states), gravity and the flags other systems read.
**Requires:** `CharacterController`, `PlayerInputReader`, `cameraPivot`, `PlayerMovementConfig`.
**Setup:** add it, assign the three references, and tag the object `Player`.
**Notes:**
- No jump. Sprint is disabled while crouching.
- Flags read by others: `IsHidden` (hiding), `IsFlashlightOn` (enemy vision), `IsPlayingAudioLog` and `IsBreathAudible` (enemy hearing), `CurrentNoiseLevel01` (hearing and footstep volume), `InputLocked` (via `SetInputLocked`).

## PlayerMovementConfig
**Purpose:** all movement, crouch, look and noise values.
**Setup:** *Create > SubjectZero > Player > Movement Config*. Used by the controller, stance and camera.
**Notes:** noise values (0–1) drive how far the monster hears you. `obstructionMask` decides what blocks standing up.

## PlayerStance
**Purpose:** crouch toggle with a ceiling check, and smooth height changes for the capsule and camera. It is a plain class created by `PlayerController`, so there is nothing to add.

## FlashlightController / FlashlightConfig
**Purpose:** toggle, battery drain and low-battery flicker.
**Requires:** Player, `PlayerInputReader`, `FlashlightConfig`, a `Light` (spot light on the camera), an optional toggle clip.
**Setup:**
1. *Create > SubjectZero > Player > Flashlight Config* (capacity, low-battery threshold, flicker, intensity).
2. Add the controller and assign the references.

**Notes:** `AddBattery(sec)` is used by pickups, and `Drain(sec)` by the stun. The light is off by default and the flicker starts below the threshold.

## FootstepController
**Purpose:** plays footsteps by locomotion mode. Volume equals the player's noise level.
**Requires:** Player, an array of clips, and `AudioManager`. Tune the walk, sneak and sprint intervals.

## PlayerKeyItems
**Purpose:** a minimal key store of string IDs. `LockedDoor` and `LevelRoom` check it.
**Setup:** one on the Player. `KeycardPickup` adds items.

## PlayerThrower
**Purpose:** throw a noise object with **G**. When it lands the monster goes to investigate.
**Requires:** Player, `PlayerInputReader`, a **NoiseProjectile prefab**.
**Setup:** assign the references. Tune `throwSpeed`, `cooldown`, `maxCarry`.
**Notes:** `ThrowablePickup` adds ammo. `OnCountChanged` is ready for a HUD, but no HUD exists yet.

## NoiseProjectile
**Purpose:** the thrown object. On impact it plays a sound and calls `entity.InvestigateNoise`.
**Setup (prefab):** mesh, **Rigidbody** (Collision Detection *Continuous Dynamic*), a Collider, the script, and an `impactClip`.
**Notes:** `noiseRange` is the radius within which the monster reacts. A throw that redirects the monster logs `RecordFightBack()`.

## PlayerBarricades
**Purpose:** a counter for carried barricades (`maxCarry`). `BarricadePickup` adds, `BarricadePoint` uses. No setup beyond adding it.

## HidingBreathController
**Purpose:** while hiding with the monster nearby, hold **Space** to hold your breath. Hold too long and you gasp, and not holding makes you audible after a grace time.
**Requires:** Player, `PlayerInputReader`, `gaspClip`.
**Setup:** add it, assign the references, and tune `sniffRange` and `maxHoldTime`. Needs `HidingSpot` triggers.
**Notes:** the monster only reacts if it is within `breathHearingRange` (EnemyConfig). `OnHintChanged` drives `HoldBreathHintUI`, which is optional.

## FlashlightStun
**Purpose:** hold **right mouse** with the flashlight on and aim at the monster. After `exposureTime` it is stunned. It drains the battery fast.
**Requires:** Player, `PlayerInputReader`, `FlashlightController`, `occlusionMask`.
**Setup:** assign the references. The mask should be walls and doors. Tune `range`, `beamAngle`, `extraDrainPerSecond`, `cooldown`.
**Notes:** stun length comes from the enemy's `CurrentStunDuration`. Attempts and successes are logged to telemetry.

## States (`States/`)
`PlayerIdleState` and `PlayerLocomotionState` are created by `PlayerController`. The locomotion state picks Sprint, Sneak or Walk and applies the crouch multiplier. No setup.s