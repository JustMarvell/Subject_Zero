# Telemetry and DDA

## TelemetryManager
**Purpose:** records player behavior, computes features every `samplingInterval` (10 s) over a 30 s rolling window, and writes one row per sample.
**Requires:** the Player reference. `TelemetryUploader` is optional.
**Setup:** one in Bootstrap. `GameManager` sets `CurrentZone`, `DDAEnabled`, `TelemetryLoggingEnabled` and `FlashlightRelevant` per zone.
**Output:** `persistentDataPath/TelemetrySessions/session_<id>.jsonl`.
**Recording API:** `RecordDeath`, `RecordNearMiss`, `RecordHideStart/End`, `RecordDarknessStart/End`, `RecordReadingStart/End`, `RecordResourceConsumed`, `RecordFightBack`, `RecordStun(success)`, `RecordSpawn`, `RecordSlipIn`, `ArmReactionWindow`.
**Features:** death_rate, near_miss_rate, avg_reaction_time, hide_ratio, movement_erraticism, resource_usage_rate, idle_ratio, reading_ratio, darkness_ratio, fight_back_rate, stun_success_rate, monster_presence_ratio, plus layout info.
**Adding a feature:**
1. Add a field to `TelemetrySample`.
2. Compute it in `SampleAndLog`.
3. To use it in the model: add it to `StressScoreCalculator` and `stress_weights.json` (if scored), `FEATURE_COLUMNS` in `train.py`, and `featureOrder` in `DDAController`. Then retrain and re-export.

## TelemetrySample
The row schema. It matches the JSONL fields and is the model input.

## StressScoreCalculator
**Purpose:** the rule-based stress score (−1 to +1) and the `too_easy / balanced / too_hard` label. It is the rule-based baseline, the training label source and the runtime fallback.
**Notes:** the normalization ceilings (6, 10, 20, 2000 ms) are placeholders. `idle_ratio` and `darkness_ratio` are model features but are not in the formula.

## DDAWeights
**Purpose:** loads the weights and thresholds from `StreamingAssets/DDA/stress_weights.json`, with a hardcoded fallback if the file fails to load.
**Setup:** keep that JSON in sync with what Python expects.

## TelemetryUploader
**Purpose:** POSTs the session file to a Google Apps Script URL.
**Setup:** put it in a persistent object and set `uploadUrl` (replace the placeholder). It uploads every 120 s, on quit-to-menu, on game complete, and on app quit.
**Notes:** it persists across scene reloads, and each new `TelemetryManager` registers itself with it.

## DDAController
**Purpose:** the single DDA authority. It adjusts the monster after each sample.
**Requires:** `telemetryManager`, an `enemies` array, and for ML a `modelAsset`.
**Setup:**
1. Assign the references.
2. Tick **useMlModel** to use the ONNX classifier, and leave it off for the rule-based baseline.
3. Keep `featureOrder` and `classOrder` identical to the exported `dda_model_metadata.json`.

**Notes:**
- The adjustment is `P(too_hard) − P(too_easy)`. With ML off, `stress_score` is used directly.
- It applies only when **every** enemy is in Patrol or Lost.
- If the model fails to load, it falls back to the rule-based score.

## DDAModelInference
A helper class (not a component) that runs the ONNX model with Unity Inference Engine on the CPU.

## ML pipeline (`ml-pipeline/`)
1. Copy the `.jsonl` sessions into `data/raw`.
2. `python train.py` trains the MLP, splitting by session, and folds normalization into the first layer.
3. `python export_onnx.py` writes `dda_model.onnx` and the metadata JSON.
4. Copy both into `Assets/_Project/Models`, assign the ONNX to `DDAController`, and match the orders.

**Notes:** the labels come from Unity, not Python. Re-train whenever the feature set changes. Sessions recorded with different mechanics shouldn't be mixed without checking.