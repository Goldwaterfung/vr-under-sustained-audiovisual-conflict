<div align="center">

# Measuring Visual Capture in Virtual Reality under Sustained Audiovisual Conflict with Third-Order Ambisonics

**VR Research Project: Spatial Audio & Behavioral Analysis**  
*Published in IEEE International Conference on Virtual Reality 2026*  
[IEEE Xplore](https://ieeexplore.ieee.org/document/11672319) | DOI: [10.1109/ICVR70658.2026.11672319](https://doi.org/10.1109/ICVR70658.2026.11672319)

![Unity](https://img.shields.io/badge/Unity-2022.3+-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-DotNet-blue?logo=csharp)
![Wwise](https://img.shields.io/badge/Wwise-Spatial%20Audio-red)
![Python](https://img.shields.io/badge/Python-3.10+-green?logo=python)

[English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

This repository contains the Unity VR experiment implementation, raw research dataset, and data analysis scripts for the research paper. *(Note: The Ambisonics audio decoder is not included in this public repository. Please contact me directly if you are interested in the spatial audio decoding pipeline.)*

</div>

---

Imagine stepping into virtual reality: a distinct sound echoes off to your left, but an intriguing visual flash draws your eyes to the right. In that split second of sensory conflict, **which sense does your brain trust—what you hear, or what you see?**

As spatial computing and mixed reality merge digital graphics with physical spaces, understanding how humans navigate sensory conflicts is critical. This project explores the boundary between sight and sound when virtual worlds intentionally pull them apart.

---

## 1. Executive Summary

* **The Driven Question:** When visual and auditory cues contradict each other in virtual reality, can high-fidelity 3D spatial audio effectively guide human attention, or does vision override sound?
* **The Setup:** We designed a VR experimental platform featuring 16-channel high-definition 3D spatial audio (Third-Order Ambisonics) paired with a decoupled motion-tracking system that measures where users look versus where they point.
* **The Discovery (*Visual Capture*):** Vision overwhelmingly dominates. When a visual decoy is placed 60°–65° away from the actual sound source, users' initial spatial judgments are pulled almost entirely toward the visual object, overriding crystal-clear 3D audio.
* **The Human Cost:** Fighting visual distractions is mentally taxing. Resolving this sensory clash significantly slowed user reaction times by **over 1.6 seconds**.
* **The Core Takeaway:** High-fidelity audio alone cannot rescue a visually confusing or misaligned VR experience. When sight and sound conflict, the human brain defaults to vision at the expense of speed, cognitive load, and immersion.

---

## 2. Experimental Apparatus & Data Pipeline

### Research Environment
* **VR Experimental Platform (Unity 3D):** Orchestrates condition randomization, trial progression, and 6DoF decoupled tracking.
* **Spatial Audio Rendering (Wwise):** Generates the 16-channel Third-Order Ambisonics auditory baseline.
* **Data Collection System:** Custom telemetry for synchronized micro-attempt tracking and macro-trial summaries.
* **Statistical Analysis (Python):** Automated pipeline for significance testing and data visualization.

<table>
  <thead>
    <tr>
      <th width="50%">Spatial Audio Lab (Speaker Dome)</th>
      <th width="50%">VR Experiment Setup</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center" width="50%"><img src="images/sound-lab.jpg" alt="Spatial Audio Lab" width="450"></td>
      <td align="center" width="50%"><img src="images/experiment.jpg" alt="VR Experiment Setup" width="450"></td>
    </tr>
  </tbody>
</table>

### Repository Organization

```text
vr-under-sustained-audiovisual-conflict/
├── Assets/
│   ├── ResearchData/                   # Raw participant session logs (P000/Session_*)
│   │   └── Participant_P000/
│   │       └── Session_YYYYMMDD_HHMMSS/
│   │           ├── trials.csv          # Macro trial-level summary records
│   │           └── trials.jsonl        # Micro attempt-by-attempt trajectories
│   └── Scripts/
│       ├── Experiment/                 # Experiment tracking & logging metrics
│       │   ├── [ExperimentTrackingManager.cs](file:///Users/goldenfung/Documents/vr-under-sustained-audiovisual-conflict/Assets/Scripts/Experiment/ExperimentTrackingManager.cs)  # Main data orchestration hub
│       │   ├── Logging/                # CsvTrialWriter, JsonlTrialWriter, ExperimentLogger
│       │   ├── Math/                   # SphericalAngles, SphericalUtil, GreatCircle
│       │   ├── Metrics/                # MetricsCalculator (AngularError, VBI, FBC)
│       │   └── Tracking/               # HeadTracker, HandPointer
│       ├── Game/                       # Trial progression & VR interactions
│       │   ├── Managers/               # LevelManager (trial schedule, lighting)
│       │   ├── Player/                 # VRPlayerController (SphereCast ray beam, trigger inputs)
│       │   └── Target/                 # TargetManager (spawning rules for 3 conditions)
│       ├── Nav/                        # Locomotion & dynamic sound offset calculation
│       │   ├── [Nav Loop.cs](file:///Users/goldenfung/Documents/vr-under-sustained-audiovisual-conflict/Assets/Scripts/Nav/Nav%20Loop.cs)             # Incongruent 60°-65° dynamic sound emitter rotation
│       │   └── GoalMovement.cs         # Spline movement
│       └── Sound/                      # Spatial audio middleware (Wwise) triggers
│           ├── DirectTrigger.cs        # Wwise animal audio event posting
│           └── EnableDecode.cs         # Spatial Ambisonics decoding toggles
├── data_analysis_pipeline/
│   └── [analyze_data.py](file:///Users/goldenfung/Documents/vr-under-sustained-audiovisual-conflict/data_analysis_pipeline/analyze_data.py)                 # Data aggregation & statistical plotting pipeline
```

### Data Collection Format

Sessions are logged automatically to `Assets/ResearchData/Participant_P000/Session_<Timestamp>/`:

#### `trials.csv`
Contains aggregated single-trial metrics:
- `TrialID`, `Condition` (`Congruent`, `Incongruent`, `AudioOnly`)
- `Response_Time_ms`, `Trial_Success`
- `Target_Azimuth_deg`, `Target_Elevation_deg`, `Decoy_Azimuth_deg`, `Decoy_Elevation_deg`
- `Head_Azimuth_AtClick_deg`, `Hand_Azimuth_deg`, `Hand_Elevation_deg`
- `Angular_Error_deg`, `Visual_Bias_Index`, `Front_Back_Confusion`, `Head_Hand_Dissociation_deg`

#### `trials.jsonl`
Contains detailed attempt history for each trial, recording all individual pointing attempts (`AttemptsAllowed = 3`) to capture within-trial spatial correction trajectories.

---

## 3. Scientific Rigor & Paradigm

In Virtual Reality (VR), visual cues frequently dominate spatial auditory localization (the ventriloquism effect). This project examines whether visual capture persists when the auditory scene is rendered using high-fidelity **Third-Order Ambisonics** (16 channels), and measures how participants correct spatial judgments over repeated response attempts.

To measure capture without prematurely eroding the conflict state, the project implements a **Decoupled Tracking Paradigm**, where participants maintain head orientation toward a visual decoy while reporting their perceived sound direction independently via a hand-held VR controller pointer.

### Experimental Conditions

The experiment consists of **5 practice trials** (Congruent) followed by **60 main trials** (20 trials per condition, randomized using a Fisher–Yates shuffle).

| Condition | Visual Cue | Auditory Cue | Spatial Disparity | Lighting State |
| :--- | :--- | :--- | :--- | :--- |
| **Congruent** | Visible 3D Target | Target Animal Sound | $0^\circ$ (Co-located) | Normal Environment (1.5 lx) |
| **Incongruent** | Visible Decoy Mesh | Target Animal Sound | $60^\circ \text{ to } 65^\circ$ Offset | Normal Environment (1.5 lx) |
| **Audio-only** | Hidden (Renderers Off) | Target Animal Sound | N/A (Pure Audio) | Ambient Dark ($0$ lx) |

### Decoupled Tracking Mechanics
- **Head Vector ($\theta_{\text{Head}}, \phi_{\text{Head}}$)**: Sampled continuously from the HMD forward direction. Serves as a proxy for visual gaze orientation toward the visual target/decoy.
- **Hand Vector ($\theta_{\text{Hand}}, \phi_{\text{Hand}}$)**: Captured from the active VR controller pointing beam at the moment of trigger confirm.
- **Conflict Maintenance**: In Incongruent trials, the system dynamically rotates the Wwise sound emitter position around the player camera relative to the visual agent by a randomized $60^\circ\text{--}65^\circ$ Y-axis angle. This keeps the conflict active regardless of target movement.

### Quantitative Findings

- **Visual Capture**: Incongruent visual cues inflate first-attempt angular error to median $60.35^\circ$ ($\text{VBI} = 0.738$), compared to $6.90^\circ$ in Congruent trials ($p < 0.001$).
  * **Takeaway:** Visual targets heavily overpower sound localization on first glance.
- **Cognitive Overhead**: Reaction times are significantly longer in Incongruent ($6235 \text{ ms}$) and Audio-only ($6454 \text{ ms}$) trials than Congruent ($4592 \text{ ms}$).
  * **Takeaway:** Resisting visual distractions or localizing without a visual anchor slows users down significantly.
- **Heterogeneous Correction**: Only Incongruent trials yield a statistically significant first-to-final angular error reduction (median drop from $60.68^\circ$ to $38.17^\circ$).
  * **Takeaway:** Over repeated attempts, users can partially correct their mistakes and re-align their spatial judgment.
- **Auditory Baseline Stability**: Front-back confusion rate is $< 0.3\%$ across all conditions.
  * **Takeaway:** Third-order Ambisonics provides a robust auditory baseline without front-back ambiguity, proving errors were due to visual bias, not poor audio quality.

![First-attempt Angular Localization Error by Condition](images/1_angular_error_by_condition.png)

![First-attempt Response Time by Condition](images/3_response_time_by_condition.png)

![First-vs-Final Angular Error by Condition](images/5_first_vs_final_angular_error.png)

---

## 4. Conclusion & Reproduction

**Impact on VR/AR UX Design:** High-fidelity 3D audio alone cannot protect users from visual distraction in VR. Cross-modal consistency (aligning visual elements with 3D audio zones) is essential for immersive user experience. Conflicting or misaligned visual elements will hijack user attention and cause severe interaction delays.

**Reproducing the Analysis:**
Statistical analysis and visualization figures are produced using Python:

```bash
python data_analysis_pipeline/analyze_data.py
```
