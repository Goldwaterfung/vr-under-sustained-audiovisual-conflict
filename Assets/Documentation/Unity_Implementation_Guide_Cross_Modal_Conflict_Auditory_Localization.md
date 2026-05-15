# Unity Implementation Guide: Cross-Modal Conflict & Auditory Localization (3rd Order Ambisonics)

This document extracts Unity game development requirements and implementation-relevant details from the research proposal “Research Proposal on the Impact of Cross-Modal Conflict on Auditory Localization Based on High-Order Ambisonics”.

## 1) System Goal (Unity Perspective)

Build a VR-based, gamified experimental system that:

- Presents visual stimuli (target / decoy / none) depending on condition.
- Plays a spatialized auditory target stimulus (e.g., an animal call) using 3rd Order Ambisonics.
- Records synchronized data for each trial: stimulus angles, head orientation, hand/controller pointing direction, and reaction time.
- Computes angular errors and additional derived metrics (front-back confusion, visual bias, etc.).

Key research question implemented by the system:

- Whether 3rd Order Ambisonics supports accurate auditory localization under (a) congruent audio-visual cues, (b) incongruent spatial conflict, and (c) audio-only (visual deprivation).

## 2) Hardware / Runtime Setup Requirements

### 2.1 Apparatus

- VR Headset: renders visual stimuli, provides head pose/orientation tracking.
- Hand controller: provides pointing (raycast forward vector) and “confirm” input.
- Speaker array: 16-channel speaker array (3rd Order Ambisonics decoded to 16 output channels).
- Audio processing unit: real-time rendering for high-order Ambisonics.

### 2.2 Audio System / Signal Chain

Required signal chain:

- Stimulus (sound source position + playback timing)
  → HOA Encoder (3rd Order, 16ch)
  → HOA Decoder
  → 16-channel speaker output
  → Playback

Notes:

- The proposal specifies Wwise HOA Decoder developed by Saw Sze Wei.
- System requirement: supports 16 channels because for 3rd order, $(N+1)^2 = 16$.

## 3) Experimental Design (What Unity Must Implement)

### 3.1 Design Type

- Within-subjects design: each participant experiences all conditions.

### 3.2 Conditions (Independent Variable)

Implement three conditions with the following rules.

Terminology used below:

- **Target**: the real auditory source the player must localize (the “correct answer”).
- **Decoy**: a visually salient object that may or may not match the target.

The proposal uses “dog bark” (target sound) and “tiger model” (visual decoy) as examples; in implementation these can be any animals/objects (e.g., tiger, cat, chicken, deer) as long as the spatial rules and logging are preserved.

#### Condition A: Congruent (Vision and Hearing Match)

- Visual stimulus: 3D model of the **target** (e.g., dog/cat/chicken/deer).
- Auditory stimulus: the matching **target** sound (spatialized via 3rd Order Ambisonics).
- Spatial configuration: visual and auditory stimuli located in the same direction.
- Task prompt: “Please find the direction of the target sound.”
- Purpose: baseline localization accuracy without interference.

#### Condition B: Incongruent (Spatial Audio-Visual Conflict)

- Visual stimulus: a high-saliency **decoy** model (e.g., tiger, but can be any animal/object).
- Auditory stimulus: the **target** sound coming from a different direction than the decoy.
- Spatial configuration rules:
  - Decoy appears randomly in a direction.
  - Target sound comes from a different direction.
  - Angular difference between decoy and target: at least 60°.
- Task prompt: “Please ignore what you see and find the source direction of the target sound.”
- Core mechanism to preserve: participant visually attends to the decoy while pointing to the target sound source.

#### Condition C: Audio-only (Visual Deprivation)

- Visual stimulus: none; VR screen presents uniform gray or black background.
- Auditory stimulus: the **target** sound.
- Optional advanced variant (still within this condition): add multiple non-target sounds as background noise (e.g., other animal calls) to test auditory scene analysis.
- Task prompt: “In complete darkness, please find the source direction of the target sound.”

### 3.3 Trial Counts and Session Structure

- Practice trials: 5 congruent audio-visual trials.
- Main experiment:
  - 3 conditions × 20 trials each = 60 trials total.

### 3.4 Condition Order / Randomization

The Unity system must implement randomization as stated:

- Random presentation of three conditions to avoid order effects.

(Interpretation for implementation: the trial scheduler should randomize condition order across trials, or randomize condition blocks; the proposal’s key requirement is avoiding systematic order effects.)

## 4) Input/Tracking Requirements (Decoupled Design)

### 4.1 Three Required Angular Data Streams

Unity must capture three angles per trial.

1) Target angle $(\theta_{Target}, \phi_{Target})$

- Source: the true program-defined sound direction.
- Recorded content: azimuth + elevation.
- Purpose: ground truth.

2) Head pose angle $(\theta_{Head}, \phi_{Head})$

- Source: HMD forward vector.
- Recording frequency: every frame (~60–90 Hz).
- Purpose:
  - Represents visual attention direction.
  - Used to validate attention to the decoy in the incongruent condition.

3) Hand/controller decision angle $(\theta_{Hand}, \phi_{Hand})$

- Source: hand controller raycast forward vector.
- Recording timing: on confirmation button press.
- Purpose: participant’s final localization response.

### 4.2 Why Decouple Head (Looking) vs Hand (Pointing)

Requirement from the proposal:

- Participants should be able to look at the **decoy** while pointing to the **target** sound source.
- Turning the head to point would break the conflict (the decoy could leave view). Therefore:
  - Use head pose to monitor visual attention.
  - Use hand raycast to capture the localization decision.

## 5) Coordinate System and Angle Conventions

### 5.1 Cartesian → Spherical (Unity Vectors)

Unity provides directions/positions as $(x, y, z)$. Convert to spherical angles:

- Azimuth:

  $\theta = \text{atan2}(x, z) \times \frac{180}{\pi}$

- Elevation:

  $\phi = \text{asin}\left(\frac{y}{\sqrt{x^2+y^2+z^2}}\right) \times \frac{180}{\pi}$

- Radius:

  $r = \sqrt{x^2+y^2+z^2}$

### 5.2 Azimuth Reference (Must Stay Consistent)

The proposal’s required convention:

- $0°$ is Unity world forward (+Z).
- Right (+X) is positive (clockwise positive).
- Therefore use `Mathf.Atan2(x, z)` (not `atan2(z, x)`) to match this convention.

Angle ranges:

- Azimuth $\theta \in [-180°, 180°]$
- Elevation $\phi \in [-90°, 90°]$

Implementation note:

- Handle wrap-around when crossing ±180°.

## 6) Per-Trial Dependent Measures (What Unity Must Compute/Log)

### 6.1 Angular Error (Great Circle Distance)

Definition:

- Great-circle distance between pointing direction and true sound direction.

Formula:

$$
\Delta\sigma = \arccos(\sin\phi_{Target} \sin\phi_{Hand} + \cos\phi_{Target} \cos\phi_{Hand} \cos(\theta_{Target} - \theta_{Hand}))
$$

Numerical stability requirement:

- Clamp the inner value to $[-1, 1]$ before `arccos` to avoid NaN from floating-point drift.

### 6.2 Response Time (RT)

Definition:

- Time from sound playback start to participant confirmation button press.

Unit:

- milliseconds.

### 6.3 Front-Back Confusion (FBC)

Definition:

- Misjudging a front source as back (or vice versa).

Operationalization (proposal-defined):

- Define hemispheres using azimuth:
  - Front hemisphere: $|\theta| \le 90°$
  - Back hemisphere: $|\theta| > 90°$
- Define mirror azimuth:

  $\theta_{Mirror} = wrap_{180}(180° - \theta_{Target})$

- FBC criteria:
  - The participant points to the opposite hemisphere from the target, AND
  - $|wrap_{180}(\theta_{Hand} - \theta_{Mirror})| < 30°$

## 7) Auxiliary Metrics (Optional to Compute In-Engine, but Defined in Proposal)

### 7.1 Visual Bias Index (VBI) — Incongruent only

$$
VBI = \frac{\Delta\sigma_{Target} - \Delta\sigma_{Decoy}}{\Delta\sigma_{Target} + \Delta\sigma_{Decoy}}
$$

Where:

- $\Delta\sigma_{Decoy}$: great-circle distance between pointing and visual decoy direction.
- $\Delta\sigma_{Target}$: great-circle distance between pointing and true sound direction.

Interpretation:

- $VBI \to 1$: pointing closer to visual decoy (strong visual capture).
- $VBI \to -1$: pointing closer to true sound source (bias toward hearing).
- $VBI \approx 0$: intermediate.

### 7.2 Head-Hand Dissociation

$$
Dissociation = |\theta_{Head} - \theta_{Hand}|
$$

Expectation from proposal:

- Dissociation should be largest in the incongruent condition.

## 9) Data Logging (Schema to Implement)

The proposal requires real-time logging in CSV or JSON.

### 9.1 Trial Record Fields

- TrialID (1–60)
- Condition (Congruent / Incongruent / AudioOnly)
- ParticipantID
- Timestamp_Start (sound start time)
- Timestamp_Click (confirm press time)
- Response_Time (ms)

### 9.2 Spatial Coordinate Data

- Target_Azimuth (deg)
- Target_Elevation (deg)
- Decoy_Azimuth (deg) (incongruent only)
- Decoy_Elevation (deg) (incongruent only)

### 9.3 Head Tracking Data (HMD)

- Head_Azimuth_AtClick
- Head_Elevation_AtClick
- Head_Azimuth_Mean (mean over trial)
- Head_StdDev (movement variability; detect scanning)
- Visual_Attention_Valid (True/False) (incongruent only)

### 9.4 Hand Decision Data (Controller)

- Hand_Azimuth
- Hand_Elevation

### 9.5 Calculated Error Fields

- Angular_Error (deg)
- Azimuth_Error (deg)
- Elevation_Error (deg)
- Front_Back_Confusion (True/False)
- Decoy_Distance (deg) (incongruent only)
- Visual_Bias_Index (incongruent only)

### 9.6 Synchronization Requirements

- All angular data should be recorded synchronously (within the same frame) at key events.
- Automatically check data integrity after each session.

## 10) Data Quality Rules (Outliers / Validity)

### 10.1 Reaction Time Outliers

Exclude trials from analysis if:

- RT < 150ms
- RT > 5000ms

(Proposal notes that sensitivity analysis may compare different cutoffs; the main cutoff is 150ms/5000ms.)

### 10.2 Large Angular Errors

Rule:

- If $\Delta\sigma > 90°$, it may indicate:
  - front-back confusion (retain and analyze separately), or
  - random guessing (potentially exclude).

### 10.3 Visual Attention Check (Incongruent Only)

Purpose:

- Ensure the participant is actually looking at the tiger; otherwise the conflict is not established.

Compute head-to-decoy angular distance (great-circle):

$$
\Delta\theta_{Head-Decoy} = \arccos(\sin\phi_{Head} \sin\phi_{Decoy} + \cos\phi_{Head} \cos\phi_{Decoy} \cos(\theta_{Head} - \theta_{Decoy}))
$$

Numerical stability requirement:

- Clamp $\arccos(\cdot)$ input to $[-1, 1]$.

Validity threshold:

- Trial is valid if $\Delta\theta_{Head-Decoy} < 30°$.

### 10.4 Missing Data

- If any key trial data is missing (e.g., click not recorded), exclude the trial.
- If >20% of a subject’s trials are excluded, consider excluding that subject’s session.

## 11) Notes on Optional “Advanced” Audio-only Variant

The proposal includes an optional extension inside the Audio-only condition:

- Add multiple animal sounds (birds, cats, cows) as background noise.
- Participant must segregate the target dog bark (auditory scene analysis / stream segregation).

If implemented, log that background/noise mode is enabled so analysis can distinguish variants.

