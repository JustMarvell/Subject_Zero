# World (`Scripts/World`)

## Zone flow
### SpawnPoint
An empty object with a unique `spawnId` (e.g. `ZoneStart`). `GameManager` moves the player here after a zone loads. The ID must match the `ZoneExitTrigger`'s `nextSpawnPointId`.

### ZoneCheckpoint
A trigger. Entering sets the respawn point to the checkpoint's position and rotation. Place one at the top of each stair, never at the bottom.

### ZoneExitTrigger
A trigger. Set `nextZoneScene` (exact scene name, in Build Settings) and `nextSpawnPointId`.

### GameCompleteTrigger
A trigger. Entering calls `GameCompleteController.TriggerGameComplete()` (the end screen).

## Hiding
### HidingSpot
A trigger volume (crate, locker, under a desk). While the player is inside, `IsHidden` is true and hide time is logged.
**Setup:** keep the volume close to the floor and walls so the monster comes near enough to sniff.

## Lights
### FlickeringLightGroup
**Purpose:** a group of lights with a flicker effect (`PlayFlicker(endState)`).
**Setup:** fill `lights`. Optionally assign a `directionalLight` (only for a global group) and a `flickerSfx`.

### RandomFlickerController
**Purpose:** random flickers and blackouts across rooms.
**Setup:** one per zone. Add an entry per room (name + group). Tune the ambient interval and chance, room-entry chance, flicker-only chance and restore delays. Blackouts log darkness to telemetry.

### RoomEntryFlickerTrigger
A trigger that asks the controller to maybe flicker a given group when the player enters. Assign `controller` and `targetGroup`.

### ZoneLightingController
**Purpose:** blackouts when the monster alerts or chases, and restoring when it is lost.
**Setup:** assign one `FlickeringLightGroup` and the restore delays. It needs `GameManager` to exist (Bootstrap). It raises `OnBlackoutChanged` for the music.

## Scares
### ScareDirector
**Purpose:** a gate for scare triggers. It blocks them during the first 20 s, during chases and reading, while caught, and when stress is above 0.4. It uses cooldowns of 25–90 s based on `stress_score`.
**Setup:** one in Bootstrap, no references.
**Use in a new scare:** call `ScareDirector.Allow()` before firing and `ScareDirector.Report()` when it starts. Without a director, `Allow()` returns true.

### CorridorGlimpse
**Purpose:** a fake monster dashes down a corridor and vanishes when you are close or shine a light on it.
**Setup:**
1. Trigger collider over the viewing area.
2. `ghostPrefab` (visual only), `startPoint`, `endPoint` ~0.8 m high.
3. `occlusionMask` (walls and doors), `sfx`.

**Notes:** it won't run during a real threat. Use 2–3 in a zone.

### BrotherVoiceTrigger
**Purpose:** plays a voice line from `voicePoint` with a subtitle.
**Setup:** trigger collider in front of a door. `voicePoint` inside the room at head height. Fill `lines` (clip + subtitle).
**Notes:** `lureEntity` sends the monster to the voice (affects telemetry; keep it the same for all testers). The first one should be harmless.

### UnseenChange
**Purpose:** the player sees an object, and when they look away it swaps to a changed version.
**Setup:** trigger collider over the viewing area. `watchPoint`, `beforeState`, `afterState`, optional `sfx` and `onChange`, and `occlusionMask`.
**Notes:** don't change anything that blocks the NavMesh. Use 4–6 per zone.

## Fight back
### BarricadePoint
**Purpose:** a doorway where the player places a barricade, which the monster breaks in ~5 s.
**Setup:**
1. An empty object with this script, and a thin **non-trigger BoxCollider** for the interact ray.
2. A child **Barricade** (mesh + solid colliders) assigned to `barricade`. **No NavMeshObstacle.**
3. Put the point on a layer that doesn't collide with the Player (e.g. `InteractOnly`), and keep it in the `PlayerInteractor` mask.

## Monster spawning
### EnemySpawnPoint
Marker with `type` (Vent, Door, Hidden), an optional `room` (leave empty for corridors) and a `warningClip`.

### EnemySpawnDirector
**Purpose:** cycles the monster: present → away → warning → respawn at a spawn point.
**Setup:** assign `points` and `sightBlockers` (walls and doors). It needs the camera tagged **MainCamera**. Time ranges are (struggling, doing well).
**Notes:** it only follows the DDA if `enemy.Difficulty` is set.

## Level randomization
### LevelRoom
**Purpose:** describes a room for randomization and spawning.
**Setup:** one per room at floor center. Fill `roomName`, `canLock`, `doors`, `spots` (item and key positions) and the area. Use **Edit Area** in the Inspector to resize.

### LevelRandomizer
**Purpose:** places locks, keys, items, hiding spots and the monster start from a seed. Use one per level scene.
**Setup:** assign `rooms`, `keyPrefab`, `exitDoor`, `items` (prefab + min/max), `hidingSpots`, `patrolRoute`, `playerSpawn`. `fixedSeed` 0 is random.
**Notes:** `minLocks` must be at least 1. `maxLocks` is exclusive, so set it one higher than you want. The exit key spawns in the first locked room.