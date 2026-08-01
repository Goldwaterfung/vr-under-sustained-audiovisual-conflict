# Measuring Visual Capture in Virtual Reality under Sustained Audiovisual Conflict with Third-Order Ambisonics

This repository contains the Unity VR experiment implementation, spatial audio decoding pipeline, raw research dataset, and data analysis scripts for investigating visual capture and spatial correction dynamics under active cross-modal conflict.

---

## 1. Project Overview

In Virtual Reality (VR), visual cues frequently dominate spatial auditory localization (the ventriloquism effect). This project examines whether visual capture persists when the auditory scene is rendered using high-fidelity **Third-Order Ambisonics** (16 channels), and measures how participants correct spatial judgments over repeated response attempts.

To measure capture without prematurely eroding the conflict state, the project implements a **Decoupled Tracking Paradigm**, where participants maintain head orientation toward a visual decoy while reporting their perceived sound direction independently via a hand-held VR controller pointer.

---

## 2. Experimental Paradigm & Conditions

The experiment consists of **5 practice trials** (Congruent) followed by **60 main trials** (20 trials per condition, randomized using a Fisher–Yates shuffle).

| Condition | Visual Cue | Auditory Cue | Spatial Disparity | Lighting State |
| :--- | :--- | :--- | :--- | :--- |
| **Congruent** | Visible 3D Target | Target Animal Sound | $0^\circ$ (Co-located) | Normal Environment (1.5 lx) |
| **Incongruent** | Visible Decoy Mesh | Target Animal Sound | $60^\circ \text{ to } 65^\circ$ Offset | Normal Environment (1.5 lx) |
| **Audio-only** | Hidden (Renderers Off) | Target Animal Sound | N/A (Pure Audio) | Ambient Dark ($0$ lx) |

### Decoupled Tracking Mechanics
- **Head Vector ($\theta_{\text{Head}}, \phi_{\text{Head}}$)**: Sampled continuously from the HMD forward direction (`HeadTracker.cs`). Serves as a proxy for visual gaze orientation toward the visual target/decoy.
- **Hand Vector ($\theta_{\text{Hand}}, \phi_{\text{Hand}}$)**: Captured from the active VR controller pointing beam (`HandPointer.cs`) at the moment of trigger confirm (`OnConfirm`).
- **Conflict Maintenance**: In Incongruent trials, `NavLoop.cs` dynamically rotates the Wwise sound emitter position around the player camera relative to the visual agent by a randomized $60^\circ\text{--}65^\circ$ Y-axis angle (`UpdateIncongruentSoundPosition()`). This keeps the conflict active regardless of target movement.

---

## 3. Mathematical Metrics & Definitions

All directional metrics are computed using spherical coordinates (Azimuth $\theta \in [-180^\circ, 180^\circ]$, Elevation $\phi$) in `MetricsCalculator.cs` and `GreatCircle.cs`:

1. **Great-Circle Angular Error ($\Delta\sigma$)**:
   $$\Delta\sigma = \arccos\left(\sin\phi_{\text{Target}}\sin\phi_{\text{Hand}} + \cos\phi_{\text{Target}}\cos\phi_{\text{Hand}}\cos(\theta_{\text{Target}}-\theta_{\text{Hand}})\right)$$

2. **Visual Bias Index (VBI)**:
   $$\text{VBI} = \frac{\Delta\sigma_{\text{Target}} - \Delta\sigma_{\text{Decoy}}}{\Delta\sigma_{\text{Target}} + \Delta\sigma_{\text{Decoy}}}$$
   *Positive VBI indicates responses drawn towards the visual decoy; negative VBI indicates responses towards the sound source.*

3. **Front-Back Confusion (FBC)**:
   Flagged when hand pointing lands in the opposite hemisphere relative to the target ($\text{sgn}(\cos\theta_{\text{Target}}) \neq \text{sgn}(\cos\theta_{\text{Hand}})$) within a $30^\circ$ tolerance of the mirrored azimuth $\theta_{\text{Mirror}} = \text{wrap180}(180^\circ - \theta_{\text{Target}})$.

4. **Head-Hand Dissociation ($D$)**:
   Great-circle angular distance between HMD forward direction and controller pointing beam direction at the snapshot moment.

---

## 4. Codebase Structure

```
vr-under-sustained-audiovisual-conflict/
├── Assets/
│   ├── ResearchData/                   # Raw participant session logs (P000/Session_*)
│   │   └── Participant_P000/
│   │       └── Session_YYYYMMDD_HHMMSS/
│   │           ├── trials.csv          # Macro trial-level summary records
│   │           └── trials.jsonl        # Micro attempt-by-attempt trajectories
│   └── Scripts/
│       ├── Experiment/                 # Experiment tracking & logging metrics
│       │   ├── ExperimentTrackingManager.cs  # Main data orchestration hub
│       │   ├── Logging/                # CsvTrialWriter, JsonlTrialWriter, ExperimentLogger
│       │   ├── Math/                   # SphericalAngles, SphericalUtil, GreatCircle
│       │   ├── Metrics/                # MetricsCalculator (AngularError, VBI, FBC)
│       │   └── Tracking/               # HeadTracker, HandPointer
│       ├── Game/                       # Trial progression & VR interactions
│       │   ├── Managers/               # LevelManager (trial schedule, lighting)
│       │   ├── Player/                 # VRPlayerController (SphereCast ray beam, trigger inputs)
│       │   └── Target/                 # TargetManager (spawning rules for 3 conditions)
│       ├── Nav/                        # Locomotion & dynamic sound offset calculation
│       │   ├── Nav Loop.cs             # Incongruent 60°-65° dynamic sound emitter rotation
│       │   └── GoalMovement.cs         # Spline movement
│       └── Sound/                      # Spatial audio middleware (Wwise) triggers
│           ├── DirectTrigger.cs        # Wwise animal audio event posting
│           └── EnableDecode.cs         # Spatial Ambisonics decoding toggles
├── data_analysis_pipeline/
│   └── analyze_data.py                 # Data aggregation & statistical plotting pipeline
```

---

## 5. Data Logging Format

Sessions are logged automatically to `Assets/ResearchData/Participant_P000/Session_<Timestamp>/`:

### `trials.csv`
Contains aggregated single-trial metrics:
- `TrialID`, `Condition` (`Congruent`, `Incongruent`, `AudioOnly`)
- `Response_Time_ms`, `Trial_Success`
- `Target_Azimuth_deg`, `Target_Elevation_deg`, `Decoy_Azimuth_deg`, `Decoy_Elevation_deg`
- `Head_Azimuth_AtClick_deg`, `Hand_Azimuth_deg`, `Hand_Elevation_deg`
- `Angular_Error_deg`, `Visual_Bias_Index`, `Front_Back_Confusion`, `Head_Hand_Dissociation_deg`

### `trials.jsonl`
Contains detailed attempt history for each trial, recording all individual pointing attempts (`AttemptsAllowed = 3`) to capture within-trial spatial correction trajectories.

---

## 6. Analysis & Reproduction

Statistical analysis and visualization figures are produced using Python:

```bash
python data_analysis_pipeline/analyze_data.py
```

### Main Research Findings
- **Visual Capture**: Incongruent visual cues inflate first-attempt angular error to median $60.35^\circ$ ($\text{VBI} = 0.738$), compared to $6.90^\circ$ in Congruent trials ($p < 0.001$).
- **Cognitive Overhead**: Reaction times are significantly longer in Incongruent ($6235 \text{ ms}$) and Audio-only ($6454 \text{ ms}$) trials than Congruent ($4592 \text{ ms}$).
- **Heterogeneous Correction**: Only Incongruent trials yield a statistically significant first-to-final angular error reduction (median drop from $60.68^\circ$ to $38.17^\circ$).
- **Auditory Baseline Stability**: Front-back confusion rate is $< 0.3\%$ across all conditions, proving third-order Ambisonics provides a robust auditory baseline without front-back ambiguity.
