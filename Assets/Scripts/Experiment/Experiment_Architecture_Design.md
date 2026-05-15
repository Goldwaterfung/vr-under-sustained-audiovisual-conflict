# Experiment Architecture Design (Cross‑Modal Conflict & Auditory Localization)

**Project**: TrustYourEars (Unity VR)

**Location**: `Assets/Scripts/Experiment/`

**Date**: 2026-01-01

## 0. Scope and Constraints

This document defines the architecture for adding **tracking** and **logging** required by the research protocol described in `Assets/Documentation/Unity_Implementation_Guide_Cross_Modal_Conflict_Auditory_Localization.md`.

### In scope

- Trial lifecycle instrumentation: start → track → confirm → compute metrics → persist record.
- Capturing three angular streams per trial:
  1) target direction (ground truth)
  2) head/HMD direction (sampled during trial)
  3) hand/controller decision direction (captured at confirm)
- Derived metrics and validity rules:
  - great‑circle angular error
  - RT (reaction time)
  - front‑back confusion (FBC)
  - head‑to‑decoy attention check (in incongruent)
  - optional: visual bias index (VBI), head‑hand dissociation
- Persistent session logging in CSV or JSON.
- Minimal integration with existing gameplay scripts:
  - `GameManager`, `LevelManager`, `TargetManager`, `TargetScript`.

### Out of scope (for this architecture doc)

- Implementing Wwise HOA encoding/decoding specifics.
- Creating UI for participant entry or session management (can be added later).
- Refactoring the entire project into a pure “experiment runner” (we integrate with current game loop).

### Guiding constraints

- **Minimal edits to existing scripts**: prefer adding small events/methods over invasive refactors.
- **Decouple measurement from gameplay**: tracking/logging must not depend on “hit detection” because the protocol defines **confirm press** as the response.
- **Deterministic conventions**: azimuth/elevation conventions must match the guide (0° = +Z, right = +X using `atan2(x, z)`).
- **Data integrity**: write records in an append‑only manner; handle missing data gracefully.

---

## 1. Purpose (Why This Module Exists)

The current project implements experimental condition presentation and gameplay loop:

- `GameManager`: global state + lighting
- `LevelManager`: condition selection and level progression
- `TargetManager`: spawns targets/decoys
- `TargetScript`: hit feedback + triggers respawn

What’s missing is the **research‑grade instrumentation layer**:

- define when a **trial starts/ends** (per protocol)
- record per‑trial ground truth and response
- sample head pose every frame
- compute error metrics and validity flags
- persist trial records for later analysis

This module adds that instrumentation layer in a way that:

- does not fight your existing gameplay logic
- can be enabled/disabled per scene or build
- yields a clean, analyzable dataset

---

## 2. High-Level Architecture

### 2.1 Core concept: “Experiment Session” and “Trial”

- A **Session** is one participant run with a unique output file.
- A **Trial** is one presentation of a condition with a single response moment.

**Current implementation note (after refactor)**

- Trial ordering and progression are **trial-driven** and owned by `LevelManager`.
- The scoring/life system has been removed.
- Trial advancement currently happens when the participant gets a **correct hit** (via `TargetScript.RespawnSequence`).

This is a practical stepping stone, but the research protocol defines trial completion on a **confirm press** (controller input) to capture hand pointing direction + RT. The tracking/logging layer should therefore be designed to support confirm-based completion even if gameplay still uses hits for feedback.

### 2.2 Proposed runtime pipeline

1. **Session start**
  - Select participant id (manual entry later, or a default)
  - Create a session output file in `Application.persistentDataPath`
  - `LevelManager` initializes the scheduled trial list (practice + balanced main trials)

2. **Trial prepare**
   - Decide condition and target/decoy placements
   - Ask existing systems (`TargetManager`) to spawn visuals for the condition
   - Start audio target stimulus (either from Wwise or existing logic)

3. **Trial run (tracking active)**
   - sample head pose each frame (~60–90 Hz)

4. **Trial confirm (response)**
   - on confirm input:
     - snapshot head pose angle at click
     - snapshot hand/controller pointing angle at click
     - compute metrics
     - stop tracking

5. **Persist record**
   - append one line (CSV) or one object (JSON) to the output file

6. **Next trial**
  - `LevelManager.AdvanceToNextTrialCondition()` selects the next condition
  - `TargetManager.RespawnTargets()` respawns content for the next trial

### 2.3 Layered responsibilities

- **Orchestration**: owns trial lifecycle, session, trial ordering.
- **Tracking**: reads transforms, generates angular streams.
- **Metrics**: pure math from angles and metadata.
- **Logging**: persistence to disk and file naming.
- **Adapters/Integration**: minimal changes to existing systems (events/hooks).

---

## 3. File Management Design (Folder Layout)

Create the following structure under `Assets/Scripts/Experiment/`.

> Note: you already created the folder; this layout is the target structure.

### 3.1 Top level

**Important: orchestration moved into existing game code.**

After refactor, the project does **not** use a separate `ExperimentSessionController` or `TrialScheduler` MonoBehaviour. Instead:

- Trial scheduling is implemented in `LevelManager` (see `InitializeTrialSchedule()` and `AdvanceToNextTrialCondition()`).
- Trial advancement is triggered from `TargetScript` after correct hit feedback.

Therefore, the `Experiment/` folder should focus on **tracking, metrics, and logging** only.

Recommended top-level files now:

- `ExperimentRuntime.cs`
  - Lightweight “experiment context” used by trackers/loggers.
  - Stores participant/session id, current trial index, and trial start time.

- `TrialRuntime.cs`
  - Holds state for the current trial only:
    - trial id, condition
    - timestamps
    - target/decoy angles
    - head samples list (or summary)
    - response snapshot (hand + head at click)

### 3.2 Configuration

- `Config/ExperimentConfig.cs` (ScriptableObject)
  - Values from protocol:
    - trials per condition
    - practice trials
    - RT cutoffs (150ms–5000ms)
    - incongruent minimum separation (>= 60°)
    - attention threshold (30°)
    - FBC threshold (mirror within 30°)
    - output format (CSV/JSON)

### 3.3 Models (data-only)

- `Models/TrialRecord.cs`
  - Serializable container matching the required schema.

- `Models/HeadSample.cs`
  - `time`, `azimuth`, `elevation`.

### 3.4 Tracking

- `Tracking/HeadTracker.cs`
  - Reads HMD forward vector each frame while enabled.
  - Produces mean/stddev + at-click snapshot.

- `Tracking/HandPointer.cs`
  - Reads controller forward vector on confirm.

- `Tracking/IConfirmInput.cs` (+ `XRConfirmInput.cs` adapter)
  - Abstract the “confirm button pressed” signal.
  - This isolates XR/Input System changes from the experiment logic.

### 3.5 Math + Metrics

- `Math/SphericalAngles.cs`
  - struct: `AzimuthDeg`, `ElevationDeg`.

- `Math/SphericalUtil.cs`
  - Vector→angles conversion (protocol-conformant)
  - wrap-to-180 utility

- `Math/GreatCircle.cs`
  - great-circle distance (deg), clamp for numerical stability

- `Metrics/MetricsCalculator.cs`
  - `AngularErrorDeg`, `FrontBackConfusion`, `HeadDecoyDistanceDeg`, `VBI`, etc.

### 3.6 Logging

- `Logging/ExperimentLogger.cs`
  - Session file management, append records.

- `Logging/CsvTrialWriter.cs` and/or `Logging/JsonTrialWriter.cs`
  - Low-level serialization

- `Logging/PathUtil.cs`
  - Creates session folder structure and safe filenames.

### 3.7 Integration / Adapters

- `Integration/TargetManagerAdapter.cs` (optional)
  - A wrapper that calls into `TargetManager` and extracts ground-truth placement.
  - This avoids polluting `TargetManager` with experiment-only logic.

---

## 4. Detailed Component Design

### 4.1 `LevelManager` (Orchestrator in current implementation)

**Purpose**: Own the trial schedule and apply the experimental condition per trial.

**Where it lives**

- `Assets/Scripts/Game/Managers/LevelManager.cs`

**Responsibilities (current)**

- Build the schedule:
  - practice = `practiceTrialCount` (Congruent)
  - main = `trialsPerCondition` × 3 conditions (Congruent/Incongruent/AudioOnly)
  - optional shuffle via `shuffleMainTrials`
- Set `currentLevelData.experimentalCondition` per trial.
- Apply lighting via `GameManager` based on condition.
- End experiment when schedule completes:
  - calls `OnAllLevelsCompleted`
  - triggers `GameWon` state for the final “completion” moment

**What it does NOT do**

- It does not compute metrics or write logs.
- It does not read head/hand transforms.

### 4.2 Trial completion trigger (current vs protocol)

**Current**

- Trial completion is triggered on a correct hit (see `TargetScript.RespawnSequence`).

**Protocol-required (recommended for tracking/logging integration)**

- Trial completion should be triggered by a confirm input event (controller button).
- Hit detection can remain as *feedback*, but should not define response time/response angle.

This is the key integration point the tracking/logging system must eventually attach to.

- Trial-level shuffle: build full list and shuffle (simplest).
- Block-level shuffle: randomize order of 3 blocks (still acceptable if you want block structure).

Store the final schedule so you can log it (reproducibility).

### 4.3 `TrialRuntime` (Transient state)

**Purpose**: Hold the current trial’s working data before it becomes a persisted `TrialRecord`.

**Typical fields**

- `TrialId`
- `Condition`
- `TargetAngles` (ground truth)
- `DecoyAngles` (nullable)
- `StartTime` (Unity `Time.time` or UTC)
- `ClickTime`
- `HeadSamples` (or incremental summary stats)
- `HeadAtClick`, `HandAtClick`

### 4.4 Tracking

#### `HeadTracker`

- `BeginTrial()` clears sample history and enables sampling.
- `Update()` records head forward vector angles.
- `EndTrial()` stops sampling.

**Outputs**

- `HeadAtClick`
- `HeadMean`, `HeadStdDev` (azimuth; optionally elevation too)
- optional: scanning detection

#### `HandPointer`

- On confirm press:
  - capture controller forward vector
  - convert to angles

### 4.5 Metrics

All metrics are pure functions:

- Convert and wrap angles consistently.
- Great-circle distance uses clamp for stability.

Metrics required by the guide:

- Angular error (great-circle between hand and target)
- RT (ms)
- FBC using hemisphere rule + mirror check
- Incongruent:
  - head-to-decoy distance (attention)
  - `Visual_Attention_Valid = (HeadDecoyDistance < 30°)`

Optional:

- VBI = (dTarget - dDecoy) / (dTarget + dDecoy)
- Head-hand dissociation

### 4.6 Logging

**Goals**

- Append-only, robust to crashes.
- Session-per-file naming with participant id.
- A single record per trial.

**Recommended default**: CSV

- easier to open in Excel/R/Python quickly
- stable schema

**Alternative**: JSON Lines

- if you later want to store full head sample time series per trial

**File path strategy**

- base: `Application.persistentDataPath/ExperimentLogs/`
- session folder: `Participant_<id>/Session_<UTC timestamp>/`
- output file: `trials.csv` (and optionally `head_samples.jsonl`)

---

## 5. Data Schema (What Will Be Logged)

### 5.1 Trial record fields (CSV columns)

This schema mirrors the guide’s required fields.

**Identity & time**

- `TrialID`
- `Condition` (Congruent/Incongruent/AudioOnly)
- `ParticipantID`
- `Timestamp_Start` (UTC ISO or session-relative)
- `Timestamp_Click`
- `Response_Time_ms`

**Ground truth**

- `Target_Azimuth_deg`
- `Target_Elevation_deg`
- `Decoy_Azimuth_deg` (blank if N/A)
- `Decoy_Elevation_deg` (blank if N/A)

**Head tracking**

- `Head_Azimuth_AtClick_deg`
- `Head_Elevation_AtClick_deg`
- `Head_Azimuth_Mean_deg`
- `Head_Azimuth_StdDev_deg`
- `Visual_Attention_Valid` (blank if N/A)
- `Head_Decoy_Distance_deg` (blank if N/A)

**Hand decision**

- `Hand_Azimuth_deg`
- `Hand_Elevation_deg`

**Computed**

- `Angular_Error_deg`
- `Azimuth_Error_deg`
- `Elevation_Error_deg`
- `Front_Back_Confusion`
- `Decoy_Distance_deg` (blank if N/A)
- `Visual_Bias_Index` (blank if N/A)
- `Head_Hand_Dissociation_deg` (optional)

**Validity / exclusions**

- `RT_Outlier` (True/False)
- `Missing_Data` (True/False)

### 5.2 Head samples (optional separate file)

If you need full time series:

- `trial_id`, `t`, `azimuth`, `elevation`

Keep head samples separate from the main CSV to avoid huge CSV rows.

---

## 6. Coordinate System & Angle Conventions (Mandatory)

Use the guide’s convention:

- 0° azimuth is Unity +Z.
- Right (+X) is positive.

Conversion (direction vector `v` normalized):

- `azimuth = atan2(v.x, v.z) * 180/pi`
- `elevation = asin(v.y) * 180/pi`

Wrap rules:

- azimuth stored in [-180, 180]

Great-circle distance uses radians internally and clamps acos input to [-1, 1].

---

## 7. Integration Points With Existing Scripts (Minimal Edits)

This section specifies the *smallest changes* needed to integrate.

### 7.1 Existing scripts summary (current roles)

- `GameManager`: state + lighting
- `LevelManager`: condition selection
- `TargetManager`: spawning
- `TargetScript`: hit feedback + triggers respawn

### 7.2 Required integration capabilities

The experiment module needs only a few hooks:

1) **Start/end of trial**
   - A way to know when the stimulus begins (sound start time) and when response occurs (confirm).

2) **Ground truth retrieval**
   - The direction/angles of the true sound source (target).
   - For incongruent: direction/angles of the visible decoy.

3) **Condition enforcement**
   - In incongruent: decoy and target directions must differ by >= 60°.
   - In audio-only: no visible objects.

### 7.3 Minimal edits recommended

#### A) `TargetManager` — add a stimulus spawn API (best option)

Add a new method (or overload) that accepts explicit placements:

- `SpawnForTrial(ExperimentalCondition condition, Vector3 targetDirection, Vector3? decoyDirection)`

And expose last placement:

- `LastTargetDirection`, `LastDecoyDirection` (or a struct)

This avoids the experiment system “guessing” where you spawned things.

#### B) `TargetScript` — stop owning the trial boundary (optional but recommended)

Right now the respawn sequence triggers when the real target is hit, and the next condition is advanced there (trial schedule). That behavior still conflicts with the research protocol where response is defined by **confirm press**.

Minimal change options:

- Option 1 (preferred): leave hit feedback intact, but end the trial on confirm input and then call `LevelManager.AdvanceToNextTrialCondition()`.
- Option 2: keep current hit-to-advance for “demo mode” and guard it behind a flag.

#### C) `LevelManager` — already owns the schedule

Condition order is currently produced internally by `LevelManager.InitializeTrialSchedule()` and applied per trial. The logging system should read the condition from `LevelManager.GetCurrentLevelData().experimentalCondition` at trial start and store it in the `TrialRecord`.

#### D) `GameManager` — keep lighting as-is

No changes required. The experiment controller can call existing methods indirectly by setting `LevelManager` condition or calling lighting directly.

### 7.4 “Adapter” alternative (if you truly want zero edits)

If modifying `TargetManager` is undesirable, create `Integration/TargetManagerAdapter.cs` that:

- invokes existing `RespawnTargets()`
- inspects spawned objects/transforms to infer target/decoy directions

This is more fragile, because it relies on naming/tags/components being consistent.

---

## 8. Recommended Implementation Order

1) Implement math + model types (angles, great-circle, record schema).
2) Implement `ExperimentLogger` and confirm it writes a record.
3) Implement `HeadTracker` + `HandPointer` and print angles to console.
4) Add a confirm-input integration (trial ends on confirm; not on hit).
5) Add integration hook in `TargetManager` to provide ground truth placements.
6) Enforce incongruent >= 60° rule.
7) Add validity rules and derived metrics.

---

## 9. Testing and Validation Checklist

- Verify azimuth convention:
  - when looking forward (+Z), azimuth ~ 0°
  - when looking right (+X), azimuth ~ +90°
  - when looking left (-X), azimuth ~ -90°
- Verify great-circle distance:
  - identical directions → 0°
  - opposite directions → 180°
- Verify incongruent rule:
  - abs angular separation between target and decoy >= 60°
- Verify attention validity:
  - if participant looks at decoy, head‑decoy distance < 30°
- Verify CSV output:
  - one line per trial
  - no missing timestamps

---

## 10. Open Decisions (To Confirm Before Coding)

These choices affect implementation but not this architecture:

1) Confirm input source
   - Unity Input System action? XR Interaction Toolkit? Oculus integration?

2) Where audio “start time” is defined
   - When you call Wwise `Post`?
   - When a target object spawns?

3) Log format
   - CSV only (recommended initially)
   - CSV + JSONL for head samples

---

## 11. Appendix: Minimal Public Interfaces (Example)

These are example interfaces to reduce coupling.

- `ITrialStimulusSpawner`
  - `SpawnTrial(TrialDefinition def) -> StimulusPlacement`
  - `CleanupTrial()`

- `IConfirmInput`
  - event `OnConfirm`

- `IExperimentLogger`
  - `Append(TrialRecord record)`

---
