# Enemy (`Scripts/Character/Enemy`)

## EnemyController
**Purpose:** the monster. It owns the state machine, the DDA-adjusted stats and the public actions other systems call.
**Requires:** `NavMeshAgent`, `EnemyConfig`, `playerTransform`, `playerController`.
**Setup:**
1. Put the monster in **Bootstrap**. `GameManager` activates it only in zones that have a `PatrolRoute`.
2. Assign the config and the player references.
3. Bake the NavMesh with **Agent Height ~1.8 m**, so the monster can't enter crouch-only passages.

**Public actions:**
- `InvestigateNoise(pos, range)` → Search.
- `TryStun()` → Stun.
- `TryBreak(barricade)` → Break.
- `Despawn()` / `SpawnAt(pos)`.
- `FreezeForCaughtSequence()`.

**Notes:**
- `ApplyDifficultyAdjustment(score)` writes the runtime `Current*` values (speeds, vision, stun, break time) and never edits the config asset. `DDAController` calls it only in safe states (Patrol or Lost).
- States must read the `Current*` speeds, not `Config`, for DDA to take effect. Check Patrol, Alert, Search and Chase.

## EnemyConfig
**Purpose:** base values for speed, vision, hearing, timings, stun and barricade.
**Setup:** *Create > SubjectZero > Enemy > Enemy Config*. Set `visionBlockingMask` to walls and doors. A window glass layer left out of the mask lets the monster see through windows.

## State flow
| State | Goes to |
|---|---|
| Patrol | Alert (sees or hears you) |
| Alert | Chase (sustained sight) or Search (timeout) |
| Search | Chase, or Lost (timeout) |
| Chase | Lost (sight lost or catch) |
| Lost | Chase, or Patrol (timeout) |
| Stun | Lost |
| Break | Search |

**Notes:** Alert arms the reaction timer. A Chase that ends without a catch counts as a near miss. Stun and Break can interrupt most states.

## EnemyPerception
**Purpose:** vision (range, cone, line of sight) and hearing. It is a plain class, so nothing to add.
**Rules:**
- A hidden player is invisible unless the flashlight is on.
- Flashlight on multiplies vision range (`flashlightVisionMultiplier`).
- Hearing range is `hearingRangeMax × player noise`.
- Audio logs and audible breath are heard even while hiding, within their own ranges.

## PatrolRoute
**Purpose:** ordered waypoints for the patrol loop.
**Setup:** an empty object with the waypoints as children, assigned to the `waypoints` array. **Only one per zone.**
**Notes:** the monster warps to waypoint 0 when the zone starts and on retry. Put waypoint 0 far from the player spawn.

## EnemyAudio
**Purpose:** tension loops (`entity_tension` channel) and stingers per state.
**Requires:** the enemy reference, clips (patrol ambience, alert, chase, stun) and `ambienceGroup`.

## EnemySpatialAudio
**Purpose:** 3D footsteps and breathing, muffled behind walls.
**Setup:**
1. Add a child named `SpatialAudio` at ~1 m height with this script.
2. On its AudioSource: breathing loop, SFX mixer group, Loop and Play On Awake on, Spatial Blend 1, Linear rolloff 1.5–20.
3. Assign `agent`, `listener` (player camera) and `occlusionMask` (walls and doors only).

## EnemyDoorInteractor
**Purpose:** opens `LockedDoor`s as the monster approaches, and closes them after.
**Setup:** add to the monster. Doors need a collider. `doorInteractRange` is 2 m.

## MimicVelocityUpdater
**Purpose:** feeds the NavMeshAgent velocity to the Mimic so its legs animate.
**Setup:** on the Mimic object, assign `mimic` and `agent`.

## Mimic (third party, `Assets/Mimic`)
**Setup:** the monster visual is the Mimic prefab with `Mimic` and the velocity updater. For fake monsters (e.g. `CorridorGlimpse`), duplicate only the visual. Remove `Movement`, the agent, colliders and enemy scripts.