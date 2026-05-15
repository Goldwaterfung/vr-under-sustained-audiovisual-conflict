# Research Proposal on the Impact of Cross-Modal Conflict on Auditory Localization Based on High-Order Ambisonics

## I. Research Background and Motivation

### 1.1 Research Background

Humans rely on multisensory integration to perceive the world, but in most cases, vision tends to dominate the overall perceptual experience (Visual Dominance). With the development of Virtual Reality (VR), Augmented Reality (AR), and immersive audio technologies, spatial audio technologies (such as Ambisonics) are becoming increasingly important in virtual environments. However, when visual and auditory information conflict, whether humans can accurately localize sound sources even with high-tech 3D audio systems remains an important research topic.

### 1.2 Research Motivation

This study aims to explore a core question: **Can high-precision 3rd Order Ambisonics technology help humans resist visual deception when vision and hearing conflict?**

Existing research mostly focuses on the integration mechanisms of vision and hearing, but less on the specific impact of visual interference on auditory localization in high-resolution spatial audio environments. This study aims to quantify this phenomenon by designing a gamified experimental system that combines cognitive psychology theories with advanced acoustic engineering technologies.

### 1.3 Research Value

This study has the following academic and application values:

- **Academic Value**: Fills the research gap in the intersection of acoustic engineering (Ambisonics), cognitive psychology, and Human-Computer Interaction (HCI).
- **Application Value**: Provides design basis for VR/AR game design, alarm systems, and blind navigation systems.
- **Methodological Contribution**: Provides a replicable method for measuring cross-modal conflict and a data analysis process.

## II. Literature Review

### 2.1 Acoustic Engineering: Ambisonics Technology

### 2.1.1 Basic Principles of Ambisonics

Ambisonics is a full-sphere surround sound technique that can capture and reconstruct the sound field in three-dimensional space. Compared to traditional stereo, Ambisonics provides higher spatial resolution and more natural sound field reconstruction.

### 2.1.2 Advantages of 3rd Order Ambisonics

Reasons for choosing 3rd Order Ambisonics in this study:

- **High Spatial Resolution**: Compared to 1st Order, 3rd Order provides 16 spherical harmonic channels, theoretically offering more precise sound source localization.
- **Reduced Confusion Rate**: High-order Ambisonics can effectively reduce Front-Back Confusion.
- **Experimental Credibility**: Using a high-precision system ensures that auditory localization errors stem from cognitive factors rather than technical limitations.

### 2.2 Multisensory Integration: From Perception to Cognition

#### 2.2.1 Visual Dominance and the Ventriloquism Effect

When visual and auditory information appear simultaneously, humans tend to prioritize visual information, even ignoring auditory information. This phenomenon is evolutionarily adaptive because vision usually provides richer spatial information. This visual dominance is classically demonstrated through the ventriloquism effect, where adaptation to audio-visual discordance results in a spatial bias toward the visual stimulus. The degree of this visual capture depends heavily on the "compellingness" of the visual-auditory pairing, providing the theoretical framework for understanding why highly salient visual stimuli are required to override auditory reality.

#### 2.2.2 Visual Saliency and Attentional Capture

In the visual perception domain, salience is the primary driver of attentional orienting during visual selection. Evolution and learned relevance increase sensitivity to certain visual categories; such salient visuals automatically capture attentional resources. A high-saliency visual decoy acts as a psychological mask, where participants might fixate on the decoy and temporarily fail to process the target sound. This automatic capture leads to hesitation and an inability to quickly make correct spatial judgments.

#### 2.2.3 Cross-Modal Spatial Conflict and Inhibitory Control

In nature, the brain has a strong "unity assumption," tending to bind visual and auditory signals from the same time and location together. When this binding is forcibly broken through spatial incongruency, it triggers attentional competition and cognitive interference. To resolve this, dynamic top-down inhibitory control is required to prevent the salience-driven capture of visual attention. Subjects must actively inhibit the automatic response of orienting towards the visual salient object and instead rely on auditory cues to complete localization. This top-down cognitive processing demands extra resources, directly leading to expected increases in reaction time and systematic angular bias.

#### 2.2.4 Asymmetries in Cross-Modal Integration

The spread of attention across modalities operates under differential constraints for temporal and spatial linking. Research highlights distinct asymmetries in cross-modal spatial attention orienting, demonstrating that visual interference disrupts auditory localization much more heavily than auditory interference disrupts visual perception. This neurophysiological asymmetry validates the focus on visual decoys as the primary mechanism for measuring spatial interference.

#### 2.2.5 Auditory Scene Analysis and Release from Visual Dominance

Auditory Scene Analysis (ASA) explains how humans distinguish specific sounds in noisy environments. Tracking a specific sound requires the brain to perform "Stream Segregation" to strip the target sound from background noise. However, when vision is removed, the suppression effect of visual dominance is lifted. Because the brain's visual cortex no longer competes for attentional resources, these resources can be fully allocated to the auditory cortex. This cross-modal compensation suggests that judgment of sound direction may be more accurate in purely auditory conditions than under misleading visual interference.

### 2.2.6 Visual Saliency and Attentional Capture

**Theoretical Explanation**:

- A high-saliency visual decoy (example: a predator image) usually attracts more attention than a target sound exemplar (example: an animal vocalization).
- Evolution and learned relevance increase sensitivity to certain visual categories; such salient visuals automatically capture attentional resources.
- This high-saliency visual stimulus automatically captures attentional resources.

**Signal Masking**:

- This is a psychological form of masking effect.
- A high-saliency visual decoy can "mask" processing of the target sound exemplar.
- Participants might fixate the decoy and temporarily fail to process the target sound, leading to hesitation and impaired spatial judgments.
- This leads to hesitation and inability to quickly make correct spatial judgments.

### 2.3 Spatial Auditory Localization Mechanism

**Application in this Study**:

- This study uses 3rd Order Ambisonics and decodes/replays it with a 16-channel speaker array to reconstruct the sound field in the listening space.
- In the audio-only condition, players rely entirely on these physical acoustic cues.
- This is a key indicator for testing the quality of the Ambisonics system.

## III. Research Questions and Hypotheses

### 3.1 Research Questions (RQ)

**RQ1**: In a high-resolution (3rd Order) sound field, to what extent does a Visual Decoy affect auditory localization accuracy?

**RQ2**: When vision is completely deprived, can users build an accurate spatial map through 3rd Order Ambisonics?

**RQ3**: Is the impact of cross-modal conflict on reaction time statistically significant?

### 3.2 Hypotheses

**H1:** In the Incongruent Condition, subjects' auditory localization error will be significantly higher than in the Congruent Condition, driven by the salience-driven visual capture (ventriloquism effect) of the visual decoy.

**H2:** In the Incongruent Condition, subjects' reaction time will be significantly longer than in the Congruent Condition, reflecting the cognitive cost of applying top-down inhibitory control to resist salience-driven visual capture.

**H3:** In the Audio-only Condition, 3rd Order Ambisonics can provide sufficiently accurate localization cues, and the error will be lower than in the Incongruent Condition.

**H4:** In the Audio-only Condition, the Front-Back Confusion Rate of 3rd Order Ambisonics will be significantly lower than in the Incongruent Condition, as visual misleading may cause front-back judgment bias (e.g., when the visual decoy is in front but the sound is behind, subjects may tend to point forward).

## IV. Research Methodology

### 4.1 Experimental Design

### 4.1.1 Design Type

Adopts a **Within-Subjects Design**, where each subject experiences all experimental conditions to control for individual differences.

### 4.1.2 Experimental Conditions (Independent Variables)

This study sets up three progressive experimental conditions through gamification to simulate cross-modal integration challenges in the real world:

**1. Congruent Condition — Vision and Hearing Match**

 
- **Visual Stimulus**: 3D `target` exemplar (example only; can be animal or object).
- **Auditory Stimulus**: Target sound exemplar (example only; e.g., animal vocalization or object sound) spatialized via 3rd Order Ambisonics and co-located with the visual.
- **Spatial Configuration**: Visual and auditory stimuli are located in the same direction.
- **Task Description**: "Please find the direction of the target sound."
- **Purpose**: Establish a Baseline to measure localization accuracy under no-interference conditions.
- **Theoretical Expectation**: This is the easiest condition because visual and auditory information are consistent, allowing seamless integration by the brain.

**2. Incongruent Condition — Visual and Auditory Spatial Conflict (Spatial Incongruency)**

 
 - **Visual Stimulus**: High-saliency visual decoy (example only; e.g., predator-like or otherwise attention-grabbing object).
 - **Auditory Stimulus**: Target sound exemplar presented from a different direction than the visual decoy.
 - **Spatial Configuration**:
    - Visual decoy: The visible target/decoy appears at its spawned world position.
    - Target sound: The sound emitter is positioned at a signed horizontal offset relative to the participant's current egocentric direction to the visible decoy.
    - Angular difference: On incongruent trials, the system rotates the camera-to-decoy direction around the world vertical axis by a random offset of 60-65 degrees to the left or right, producing an approximately 60-65 degree separation between the apparent visual direction and the auditory source direction from the participant's point of view.
 - **Task Description**: "Please ignore the visual object you see and find the source direction of the target sound."
 - **Core Mechanism**:
     - **Visual Capture**: The high saliency of the visual decoy automatically attracts attention.
     - **Conflict caused by Spatial Incongruency**: Inconsistent directions of visual object and sound source force subjects to perform cross-modal "unbinding".
     - **Inhibitory Control Demand**: Players must actively suppress the automatic response of "orienting towards the visual salient object" and rely on auditory cues.
 - **Purpose**: Quantify the intensity of visual interference (visual capture / attentional capture) on auditory localization.
 - **Theoretical Expectation**:
     - Significantly increased reaction time (requires prefrontal inhibitory control).
     - Increased angular error (some players will be captured by the visual decoy).
     - Error pattern: Localization biased towards the visual decoy's direction.

**3. Audio-only Condition — Visual Deprivation**

- **Visual Stimulus**: None (VR screen presents a uniform gray or black background).
 - **Auditory Stimulus**: Target sound exemplar.
 - **Ambient Sound Setting (Advanced)**:
     - Single target-sound exemplar.
 - **Task Description**: "In complete darkness, please find the source direction of the target sound."
- **Core Mechanism**:
    - **Release from Visual Dominance**: Without visual input, the auditory system gains full attentional resources.
    - **Pure Auditory Navigation**: Completely rely on ITD, ILD, and spectral cues.
    - **Auditory Scene Analysis** (Advanced): Need to separate the target from multiple sound sources.
- **Purpose**:
    - Test the localization precision of 3rd Order Ambisonics.
    - Verify "whether no vision is better than wrong vision".
    - Evaluate front-back confusion rate.
- **Theoretical Expectation**:
    - Angular error lower than the Incongruent Condition (no visual interference).
    - Possibly lower than the Congruent Condition (visual resources released to hearing).
    - Front-back confusion rate will be the main challenge.

### 4.1.3 Dependent Variables

This study records three sets of key angular data to comprehensively analyze players' visual attention and auditory decisions:

**A. Definition of Three Sets of Angular Data**

1. **Target Angle** — $\theta_{Target}, \phi_{Target}$
    - **Source**: True position of the sound generated by the program.
    - **Operational Definition**: Target azimuth and elevation are computed at the response snapshot from the vector extending from the participant's head position to the current ground-truth source position. In the Congruent and Audio-only conditions, the ground-truth source is the real target object's world-space transform position. In the Incongruent condition, the ground-truth source is the sound-emitter object's world-space transform position. The sound-emitter SphereCollider has no center offset, so the transform position coincides with the SphereCollider center.
    - **Recorded Content**: Azimuth and Elevation.
    - **Significance**: Ground Truth, used as the baseline for error calculation.
2. **Head Pose Angle** — $\theta_{Head}, \phi_{Head}$
    - **Source**: Forward Vector of the VR Headset.
    - **Recording Frequency**: Recorded every frame (approx. 60-90 Hz).
    - **Significance**:
        - Represents the player's **visual attention direction**.
        - Used to verify if the player is actually looking at the visual decoy.
        - Can filter valid samples (exclude trials where stimuli were not looked at).
    - **Academic Value**: Proves that the player is indeed in a "cross-modal conflict" state.
3. **Hand Controller Angle** — $\theta_{Hand}, \phi_{Hand}$
    - **Source**: Forward Vector of the active hand controller (`activeController.forward`).
    - **Operational Definition**: Hand azimuth and elevation are computed from the controller's forward pointing direction at the first response snapshot. They are not derived from the raycast hit point on a target object.
    - **Recording Timing**: At the first response snapshot triggered by the player's fire/confirm input.
    - **Significance**:
        - Represents the player's **auditory localization decision**.
        - This is the final behavioral output.
        - Used to calculate angular error.

**Necessity of Decoupling Vision and Decision**:

In traditional localization experiments, subjects need to "turn their head to point" to the sound source, which can disrupt the visual stimulus (because turning the head may move the visual decoy out of view). This study solves this problem through a **Decoupled Design**:

> "To preserve the cross-modal conflict condition without disrupting the visual stimulus, we decoupled the visual attention mechanism from the auditory localization response. Visual attention was monitored using HMD orientation, ensuring the participant's visual field remained engaged with the visual decoy. Auditory localization was captured via hand-controller raycasting, allowing participants to indicate the perceived sound source location without averting their gaze."

This manual response is operationalized as the active controller's forward direction at the response snapshot rather than the geometric hit point of the raycast.

This design allows players to "look at the visual decoy with their eyes and point to the target sound with their hand", perfectly maintaining the cross-modal conflict state.

**B. Main Dependent Variables**

1. **Angular Error** — $\Delta\sigma$
    - **Definition**: Great Circle Distance between the player's pointing position and the actual sound source position.
    - **Operationalization**: For all analyses, $(\theta_{Target}, \phi_{Target})$ are computed at the response snapshot from the vector between the participant's head position and the current ground-truth source transform. In the Incongruent condition this source is the sound-emitter transform; in the Congruent and Audio-only conditions it is the real target transform. Because the sound-emitter SphereCollider has no center offset, its transform position coincides with the collider center.
    - **Calculation Formula** (Spherical Geometry):
    
    $\Delta\sigma = arccos(\sin\phi_{Target} \sin\phi_{Hand} + \cos\phi_{Target} \cos\phi_{Hand} \cos(\theta_{Target} - \theta_{Hand}))$
    
    **Numerical Stability (Implementation Note)**: Due to floating-point errors, the value inside the parenthesis might slightly exceed $[-1, 1]$ (e.g., 1.0000001), causing $\arccos(\cdot)$ to return NaN. It is recommended to clamp the value first:
    
    Let $c = \sin\phi_{Target} \sin\phi_{Hand} + \cos\phi_{Target} \cos\phi_{Hand} \cos(\theta_{Target} - \theta_{Hand})$
    
    $c' = min(1, max(-1, c))$
    
    Then calculate $\Delta\sigma = arccos(c')$.
    
    Where:
    
    - $(\theta_{Target}, \phi_{Target})$: Azimuth and Elevation of the current ground-truth sound source relative to the participant's head position.
    - $(\theta_{Hand}, \phi_{Hand})$: Azimuth and Elevation of the active controller's forward direction.
    - **Unit**: Degrees.
    - **Significance**:
        - Core indicator measuring localization accuracy.
        - Can distinguish systematic bias (e.g., visual capture) from random error.
    - **Analysis Method**:
        - Calculate Mean Error.
        - Calculate Absolute Error.
        - Plot Error Vector Plot to show bias direction.
2. **Response Time (RT)**
    - **Definition**: Time difference from the start of sound playback to the player pressing the confirmation button.
    - **Unit**: Milliseconds (ms).
    - **Significance**:
        - Reflects Cognitive Load.
        - Long RT indicates the brain needs more time for conflict resolution.
    - **Expected Pattern**:
        - Congruent: Shortest (approx. 500-800ms).
        - Incongruent: Longest (approx. 1000-1500ms) — Evidence of cognitive interference caused by cross-modal conflict.
            - Audio-only: Medium (approx. 700-1000ms).
3. **Front-Back Confusion Rate**
    - **Definition**: Percentage of times a front sound is misjudged as back (or vice versa).
    - **Judgment Criteria (Operationalization)**: Front-back confusion belongs to "mirror errors along the Interaural Axis". This study mainly uses azimuth for judgment:
        - Define Front Hemisphere: $|\theta| \le 90°$; Back Hemisphere: $|\theta| > 90°$.
        - Define Target Mirror Azimuth: $\theta_{Mirror} = wrap_{180}(180° - \theta_{Target})$.
        - If the subject points to the opposite hemisphere from the target, and $|wrap_{180}(\theta_{Hand} - \theta_{Mirror})| < 30°$, it is marked as Front-Back Confusion (FBC).
    - **Significance**:
        - Indicator specific to acoustic systems.
        - Evaluate whether 3rd Order Ambisonics can effectively reduce such errors.
    - **Theoretical Background**:
        - Human ear structure leads to identical ITD and ILD for front-back symmetric positions.
        - Can only rely on spectral cues for distinction, and Ambisonics order affects the precision of spectral cues.

**C. Auxiliary Analysis Indicators**

1. **Visual Bias Index (VBI)**
    - **Calculation Method (Range $[-1, 1]$)**:
    
    $VBI = \frac{\Delta\sigma_{Target} - \Delta\sigma_{Decoy}}{\Delta\sigma_{Target} + \Delta\sigma_{Decoy}}$
    
    Where:
    
    - $\Delta\sigma_{Decoy}$: Great circle distance between player pointing and the visual decoy direction, computed from the vector between the participant's head position and the decoy target object's world-space transform position.
    - $\Delta\sigma_{Target}$: Great circle distance between player pointing and true sound source.
    - **Interpretation**: $VBI \to 1$ indicates pointing closer to the visual decoy (strong visual capture); $VBI \to -1$ indicates closer to the true sound source (bias towards hearing); $VBI \approx 0$ indicates in between. This index avoids extreme values when the denominator approaches 0 in ratio indices, facilitating statistical analysis.
2. **Head-Hand Dissociation**
    - **Definition**: Great Circle Distance between head orientation and hand pointing direction at the response snapshot.
    - **Calculation Method**:
    
    $Dissociation = arccos(\sin\phi_{Head} \sin\phi_{Hand} + \cos\phi_{Head} \cos\phi_{Hand} \cos(\theta_{Head} - \theta_{Hand}))$
    
    - **Significance**: Measures the player's ability to "look at one place, point to another".
    - **Expectation**: Dissociation should be largest in the Incongruent group.

### 4.2 Experimental System Setup

### 4.2.1 Apparatus

- **VR Headset**: Used to present visual stimuli and track head direction.
- **Hand Controller**: Equipped with Raycast function to record player pointing.
- **Speaker Array**: 16-channel speaker array (3rd Order Ambisonics decoded to 16 output channels).
- **Audio Processing Unit**: Real-time rendering of high-order Ambisonics sound field.

### 4.2.2 Software Setup

**Game Engine**:

- Unity

**Spatial Audio**:

- **Ambisonic**: Supports 3rd Order encoding and decoding.
    - Wwise HOA Decoder developed by Saw Sze Wei.
    - Requirement: Supports 16 channels (3rd Order = $(N+1)^2 = 16$).

**Audio Rendering and Output Chain (Signal Chain)**:

- Stimulus (Sound source position/Playback timing) → HOA Encoder (3rd Order, 16ch) → HOA Decoder → 16-channel Speaker Output → Playback.
- Synchronous Recording: Stimulus parameters, head orientation, hand pointing, and reaction time for each trial.

**Data Logging System**

The system needs to record the following complete data structure in CSV or JSON format in real-time:

[Trial Record]
- TrialID: Trial number (1-60)
- Condition: Condition type (Congruent / Incongruent / AudioOnly)
- ParticipantID: Subject ID
- Timestamp_Start: Time when sound starts playing
- Timestamp_Click: Time when player presses confirmation button
- Response_Time: Timestamp_Click - Timestamp_Start (ms)

[Spatial Coordinate Data]
- Target_Azimuth: Target Azimuth (degrees)
- Target_Elevation: Target Elevation (degrees)
- GroundTruth_Source: Ground-truth source used for target-angle calculation (`realTarget` in Congruent/Audio-only, `soundEmitter` in Incongruent)
- Decoy_Azimuth: Visual Decoy Azimuth (Incongruent condition only)
- Decoy_Elevation: Visual Decoy Elevation (Incongruent condition only)

[Head Tracking Data (Headset)]
- Head_Azimuth_AtClick: Head Azimuth when clicked
- Head_Elevation_AtClick: Head Elevation when clicked
- Head_Azimuth_Mean: Mean head azimuth during the trial
- Head_Azimuth_StdDev: Circular standard deviation of head azimuth during the trial (detecting scanning)
- Visual_Attention_Valid: Whether attention check passed (Incongruent only; True/False)
- Head_Decoy_Distance: Great circle distance between head direction and decoy direction at the response snapshot (Incongruent only)

[Hand Decision Data (Controller)]
- Hand_Azimuth: Azimuth of the active controller's forward direction
- Hand_Elevation: Elevation of the active controller's forward direction

[Calculated Error]
- Angular_Error: Great Circle Distance Error (degrees)
- Azimuth_Error: Pure Azimuth Error (degrees)
- Elevation_Error: Pure Elevation Error (degrees)
- Front_Back_Confusion: Boolean (True/False)
- Decoy_Distance: Great circle distance between pointing and visual decoy (degrees; Incongruent only)
- Visual_Bias_Index: Visual Bias Index VBI (Incongruent only)
- Head_Hand_Dissociation: Great circle distance between head direction and hand direction at the response snapshot

**Data Synchronization and Verification**:

- All angular data should be recorded synchronously (within the same frame).
- Automatically check data integrity after each Session.
- Automatically flag outliers (e.g., RT < 100ms or > 10000ms).

### 4.3 Experimental Procedure

### 4.3.1 Subject Recruitment

- **Sample Size**: Plan to recruit 30 subjects.

**Power Rationale**: This study uses a Within-Subjects Design, which generally has higher power. Based on G*Power 3.1 power analysis for one-way repeated measures ANOVA, setting $alpha = 0.05$, Power ($1-beta$) = 0.8, and using a medium effect size $f = 0.25$ as a conservative estimate, the result shows a minimum sample size of $N=28$; therefore, this study plans to recruit $N=30$ to ensure sufficient power and allow for a small amount of invalid data.

- **Inclusion Criteria**:
    - Normal hearing (Pure tone audiometry < 25dB HL).
    - Normal or corrected-to-normal vision.
    - No vestibular dysfunction.
    - No history of VR motion sickness.

### 4.3.2 Experimental Procedure

**Phase 1: Practice Trials**

- Purpose: Familiarize with operation and task.
- Content: 5 congruent audio-visual localization tasks.
- Time: Approx. 3 minutes.

**Phase 2: Main Experiment**

- Order: Random presentation of three conditions to avoid order effects.
- Each Condition: 20 Trials.
- Total Trials: 60.
- Estimated Time: 20-25 minutes.

**Phase 3: Post-Experiment Questionnaire**

- Subjective difficulty assessment.
- Strategy usage inquiry.
- Time: 5 minutes.

### 4.4 Data Processing Flow

### 4.4.1 Data Cleaning

Data cleaning is a key step to ensure research quality. The following are detailed screening criteria and processing methods:

**1. Outlier Removal**

**Reaction Time too short (< 150ms)**:

- **Judgment Reason**: Human neural conduction limit is about 200ms, including:
    - Auditory processing: approx. 50ms.
    - Cognitive decision: approx. 100ms.
    - Motor response: approx. 50ms.
- **Literature Basis**: Simple reaction times are rarely below approx. 200ms (e.g., Whelan, 2008).
- **Possible Causes**: Accidental press, predictive pressing, misunderstanding task.
- **Handling**: Directly exclude the Trial, not included in analysis.

**Reaction Time too long (> 5000ms)**:

- **Judgment Reason**: Over 5 seconds usually represents non-task related behavior.
- **Possible Causes**: Distraction, confusion, equipment failure.
- **Handling**: Exclude the Trial.

**Conservative Estimate**: Expect about 5-10% of Trials per subject to be excluded.

**Sensitivity Analysis**: To ensure robustness of results, compare whether main statistical conclusions are consistent under different RT exclusion thresholds (e.g., 100ms / 150ms / 200ms) to avoid single cutoff point affecting inference.

**2. Angular Error Outliers (> 90 degrees)**:

- **Judgment Criteria**: When $\Delta\sigma > 90°$ (pointing to the opposite hemisphere of the sound source).
- **Possible Causes**:
    - Front-Back Confusion — Retain, analyze separately.
    - Completely random guess — If a subject has multiple such errors, consider excluding the entire Session.
- **Handling**:
    - If it meets Front-Back Confusion (FBC) criteria (see 4.1.3), mark as "FBC" and retain.
    - If it is a completely outrageous angle, exclude.

**3. Visual Attention Check (Incongruent Condition Only)**

**Purpose**: Ensure the subject is actually looking at the visual decoy, otherwise the conflict is not established.

**Check Criteria**:

- Calculate angular difference between head orientation and decoy position:
    
    $\Delta\theta_{Head-Decoy} = arccos(\sin\phi_{Head} \sin\phi_{Decoy} + \cos\phi_{Head} \cos\phi_{Decoy} \cos(\theta_{Head} - \theta_{Decoy}))$
    
    **Numerical Stability (Implementation Note)**: Also recommend clamping the input value of $\arccos(\cdot)$ to $[-1, 1]$ to avoid NaN caused by floating-point errors.
    
- **Valid Trial Standard**: $\Delta\theta_{Head-Decoy} < 30°$ at the response snapshot (Head looking near the visual decoy when the response is captured).
- **Exclusion Reason**: If the subject's head orientation at the response snapshot is not near the decoy, the conflict condition is treated as not sufficiently established for the main analysis of angular error/reaction time.

**Failure of Visual Capture**: The proportion of excluded Trials mentioned above will be retained and reported as a secondary outcome indicator measuring visual decoy saliency and attentional traction.

**4. Coordinate Conversion**

**From Cartesian to Spherical**:

Unity usually outputs $(x, y, z)$ coordinates, which need to be converted to $(theta, phi, r)$:

$\theta = \text{atan2}(x, z) \times \frac{180}{\pi}$

$\phi = \text{asin}(\frac{y}{\sqrt{x^2+y^2+z^2}}) \times \frac{180}{\pi}$

$r = \sqrt{x^2+y^2+z^2}$

**Azimuth Definition (Must be consistent throughout)**: This study defines $0°$ as Unity world coordinate forward ($+Z$, Forward), and right ($+X$) as positive direction (clockwise positive). Therefore, use $\text{atan2}(x, z)$ (Unity/C# corresponds to `Mathf.Atan2(x, z)`) to comply with this navigation definition; if using different coordinate or angle conventions, adjust atan2 parameters and sign direction accordingly.

Where:

- $\theta$: Azimuth, range $[-180°, 180°]$, 0 degrees is forward.
- $\phi$: Elevation, range $[-90°, 90°]$, 0 degrees is horizontal.
- $r$: Distance (fixed as unit sphere in this experiment).

**Coordinate System Standardization**:

- Ensure all angles use the same reference frame (e.g., Forward=0 degrees, Clockwise positive).
- Handle cases where angles cross ±180 degrees boundary.

**5. Missing Value Processing**

- If any key data of a Trial is missing (e.g., Click event not recorded), exclude the entire Trial.
- If more than 20% of Trials for a subject are excluded, consider excluding all data for that subject.

### 4.4.2 Data Segmentation

Record data according to three key angles:

- **Target Angle** ($\theta_{Target}$): Coordinates generated by the program.
- **Target Angle** ($\theta_{Target}$): Egocentric direction from the participant's head position to the current ground-truth source transform at the response snapshot.
- **Visual Angle** ($\theta_{Head}$): Where the player looks (VR Headset).
- **Decision Angle** ($\theta_{Hand}$): The active controller's forward pointing direction at the response snapshot.

### 4.5 Statistical Analysis Methods

### 4.5.1 Descriptive Statistics

- Calculate Mean and Standard Deviation (SD) for each condition.
- Plot error distribution graphs and reaction time bar charts.

### 4.5.2 Inferential Statistics

**Logical Framework of Statistical Testing**:

This study adopts a **Hierarchical Testing** strategy:

1. First use ANOVA to test "if there is an overall difference".
2. If ANOVA is significant, use Post-hoc tests to find "which two groups differ".
3. Calculate effect size to quantify "how big the difference is".

---

**1. One-way Repeated Measures ANOVA**

**Purpose**:

Test whether the three conditions (Congruent, Incongruent, Audio-only) have a statistically significant effect on dependent variables (angular error, reaction time).

**Why Repeated Measures**:

- Because it is a **Within-Subjects Design**, the same subject experiences all conditions.
- This controls for individual differences and increases Statistical Power.

**Null Hypothesis ($H_0$)**:

$mu_{Congruent} = mu_{Incongruent} = mu_{AudioOnly}$

(Population means of the three conditions are equal)

**Alternative Hypothesis ($H_1$)**:

At least two group population means are unequal.

**Significance Level**:

$alpha = 0.05$

**Assumptions Check**:

- **Normality**: Use Shapiro-Wilk test.
- **Sphericity**: Use Mauchly's Test.
    - If sphericity is violated, use Greenhouse-Geisser correction.

**Robustness Backup**: If angular error or reaction time significantly violates normality/homogeneity assumptions, Linear Mixed-Effects Model (LMM; subject as random effect) will be used as supplementary analysis to test the robustness of main conclusions.

**ANOVA Table Example**:

| Source | SS | df | MS | F | p | $\eta^2_p$ |
| --- | --- | --- | --- | --- | --- | --- |
| Condition | 125.3 | 2 | 62.65 | 8.42 | .001 | .225 |
| Error | 430.7 | 58 | 7.43 | - | - | - |

**Result Interpretation**:

- $F(2, 58) = 8.42, p = .001$, reached significance.
- Conclusion: "The three conditions have a significant effect on angular error."
- But ANOVA cannot tell us "which two groups differ", post-hoc comparison is needed.

---

**2. Post-hoc Analysis — Paired Samples t-test**

Because 3 pairwise comparisons are needed, **Multiple Comparison Correction** is required to avoid Type I error inflation.

**Bonferroni Correction**:

- Adjusted significance level: $\alpha_{adjusted} = \frac{0.05}{3} = 0.0167$.
- i.e., $p < 0.0167$ is considered significant.

**Three Pairwise Comparisons**:

**Comparison A: Incongruent vs. Congruent**

- **Purpose**: Verify if visual interference increases error.
- **Expectation**: $\mu_{Incongruent} > \mu_{Congruent}$ (One-tailed test).
- **Hypothetical Result Example**:
    - $t(29) = 4.25, p < .001, d_z = 0.78$.
    - Conclusion: "Angular error in the Incongruent group is significantly higher than in the Congruent group, confirming the interference effect of cross-modal conflict."

**Comparison B: Incongruent vs. Audio-only**

- **Purpose**: Verify "if wrong vision is worse than no vision".
- **Expectation**: $\mu_{Incongruent} > \mu_{AudioOnly}$.
- **Theoretical Significance**: If significant, proves that the negative impact of visual decoy exceeds visual deprivation.
- **Hypothetical Result Example**:
    - $t(29) = 3.12, p = .004, d_z = 0.57$.
    - Conclusion: "Misleading visual information causes greater localization error than no visual information."

**Comparison C: Audio-only vs. Congruent**

- **Purpose**: Evaluate accuracy of pure auditory localization.
- **Possible Result**:
    - If $\mu_{AudioOnly} \approx \mu_{Congruent}$ (no significant difference), indicates 3rd Order Ambisonics is sufficient for accurate localization.
    - If $\mu_{AudioOnly} < \mu_{Congruent}$, indicates removing vision actually improves performance (cross-modal compensation).
- **Hypothetical Result Example**:
    - $t(29) = -0.85, p = .401, d_z = -0.16$ (no significant difference).
    - Conclusion: "Localization accuracy in Audio-only condition is comparable to audio-visual congruent condition."

---

**3. Effect Size Calculation**

**Why Effect Size?**

- $p$ value only tells us "if there is a difference", but not "how much".
- Effect size quantifies "Practical Significance".

**Effect Size for Paired Samples (Repeated Measures): Cohen's $d_z$ (Recommended)**

Since this study is a within-subjects design (paired samples), it is recommended to use $d_z$ (using the standard deviation of "paired differences" as the denominator) to avoid underestimating effect size by including inter-subject individual differences in the denominator:

$d_z = \frac{Mean_D}{SD_D}$

Where:

- $D_i = X_{i,Condition1} - X_{i,Condition2}$ (Paired difference for the $i$-th subject in two conditions).
- $Mean_D = \frac{1}{n}\sum_{i=1}^{n} D_i$ (Mean difference).
- $SD_D$: Standard deviation of differences.

**Effect Size Interpretation Standards (Cohen, 1988)**:

- $|d| = 0.2$: Small effect.
- $|d| = 0.5$: Medium effect.
- $|d| = 0.8$: Large effect.

**Reporting in Paper**:

> "The incongruent condition produced significantly larger angular errors than the congruent condition, $t(29) = 4.25, p < .001, d_z = 0.78$, representing a large effect size. This indicates that cross-modal conflict substantially impaired auditory localization accuracy."

---

**4. Front-Back Confusion Rate Analysis**

This is an indicator specific to acoustic research and needs separate analysis.

**Calculation Method**:

$FBC_{Rate} = \frac{\text{Number of Front-Back Confusions}}{\text{Total Trials}} \times 100\%$

**Comparison Between Conditions**:

- Use **Chi-square Test** or **McNemar Test** (Paired categorical data).
- Compare if FBC rates differ significantly among the three conditions.

**Expected Result**:

- Congruent: Lowest (visual aid reduces confusion).
- Audio-only: Medium (completely rely on auditory cues).
- Incongruent: Possibly higher (visual misleading plus auditory uncertainty).

---

**5. Visual Bias Index (VBI) Analysis**

**Purpose**: Use the auxiliary indicator defined in Section 4.1.3 to directly test whether responses in the Incongruent Condition are systematically biased toward the visual decoy, thereby providing a formal statistical test of the ventriloquism effect predicted in **H1**.

**Primary Analysis Method**:

- For each participant, first calculate the mean $VBI$ across valid Incongruent trials.
- Then conduct a **One-sample t-test** comparing the participant-level mean $VBI$ against $0$.
- Interpretation of the reference value:
    - $VBI = 0$: No systematic bias; pointing lies midway between target and decoy on average.
    - $VBI > 0$: Bias toward the visual decoy (visual capture).
    - $VBI < 0$: Bias toward the true sound source (auditory dominance).

**Null Hypothesis ($H_0$)**:

$\mu_{VBI} = 0$

**Alternative Hypothesis ($H_1$)**:

$\mu_{VBI} > 0$

**Inference Logic**:

- If the mean $VBI$ is significantly greater than $0$, this will be treated as direct quantitative evidence that incongruent localization responses are systematically attracted toward the visual decoy rather than being distributed randomly.
- This analysis operationalizes the salience-driven visual capture mechanism discussed in the literature review and strengthens the interpretation of increased angular error as a true ventriloquism effect rather than nonspecific noise.

**Robustness Backup**:

- If the distribution of participant-level $VBI$ values significantly departs from normality, a **Wilcoxon signed-rank test** against $0$ will be used as a non-parametric confirmation.
- As a descriptive companion metric, this study will also report the proportion of Incongruent trials in which $\Delta\sigma_{Decoy} < \Delta\sigma_{Target}$, providing an intuitive estimate of how often participants were behaviorally captured by the visual decoy.

---

**6. Head-Hand Dissociation Analysis**

**Purpose**: Test whether participants are behaviorally decoupling visual attention from auditory localization response under cross-modal conflict. This serves as the most direct behavioral indicator of top-down inhibitory control and supports the cognitive interpretation of **H2**.

**Primary Analysis Method**:

- Compute Head-Hand Dissociation for each trial as:

$Dissociation = arccos(\sin\phi_{Head} \sin\phi_{Hand} + \cos\phi_{Head} \cos\phi_{Hand} \cos(\theta_{Head} - \theta_{Hand}))$

- For each participant, calculate the mean dissociation separately for the Congruent and Incongruent conditions.
- Conduct a **Paired Samples t-test** comparing mean Head-Hand Dissociation between the Incongruent and Congruent conditions.

**Null Hypothesis ($H_0$)**:

$\mu_{Dissociation,Incongruent} = \mu_{Dissociation,Congruent}$

**Alternative Hypothesis ($H_1$)**:

$\mu_{Dissociation,Incongruent} > \mu_{Dissociation,Congruent}$

**Inference Logic**:

- A significantly larger dissociation in the Incongruent condition will indicate that participants are maintaining gaze near the visual decoy while directing their manual response elsewhere, consistent with active suppression of the visually driven orienting response.
- This provides a direct bridge from the theoretical claim of inhibitory control to an observable behavioral marker in the experiment.

**Robustness Backup**:

- If the paired differences violate normality, the **Wilcoxon signed-rank test** will be used as a non-parametric alternative.

---

**7. Response Time Analysis and Correlation Structure**

Besides angular error, reaction time is also an important dependent variable.

**ANOVA + Post-hoc**:

- Repeat steps 1-2 above for reaction time testing.

**Expected Result**:

- RT in Incongruent group significantly longer than Congruent group.
- This reflects inhibitory control cost under cross-modal conflict: Brain needs extra time to inhibit visual attention traction and complete auditory localization decision.

**Correlation Analysis A: Speed-Accuracy Tradeoff**:

- Calculate the correlation coefficient between participant-level mean RT and participant-level mean Angular Error.
- Test whether slower responses are associated with smaller or larger localization error (Speed-Accuracy Tradeoff).

**Correlation Analysis B: Cognitive Cost and Perceptual Capture**:

- Within the Incongruent condition, calculate the correlation between participant-level mean RT and participant-level mean $VBI$.
- If the variables satisfy parametric assumptions, use **Pearson correlation**; otherwise, use **Spearman rank correlation**.

**Theoretical Interpretation**:

- A **negative correlation** ($RT \uparrow$, $VBI \downarrow$) would suggest that participants who spend more time resolving the conflict are better able to resist visual capture, consistent with successful inhibitory control.
- A **positive correlation** ($RT \uparrow$, $VBI \uparrow$) would suggest that prolonged processing reflects unresolved conflict that still ends in stronger visual dominance.
- A **null correlation** would suggest that the temporal cost of conflict and the spatial magnitude of visual capture may be partially dissociable processes.

**Supplementary Robustness Option**:

- Because RT and $VBI$ are both available at the trial level, a supplementary **Linear Mixed-Effects Model** may be conducted to test whether trial-level RT predicts trial-level $VBI$ with participant as a random effect, thereby preserving within-subject structure and avoiding pseudoreplication from naive pooling.

## V. Expected Results and Discussion

### 5.1 Expected Results

### 5.1.1 Cost of Cross-Modal Conflict

Expect "Incongruent Group" compared to "Congruent Group" to show:
- **Increased Angular Error**: Visual capture leads players to point at the visual decoy instead of the target sound source.
- **Prolonged Reaction Time**: Brain needs extra time for inhibitory control.
- **Statistical Significance**: $p < 0.01$.

### 5.1.2 Performance of High-Order Ambisonics

Expect "Audio-only Group" to demonstrate:

- **Low Angular Error**: Mean error < 10 degrees.
- **Low Front-Back Confusion Rate**: < 15%.
- **Proof of Technical Advantage**: 3rd Order Ambisonics is sufficient to support blind navigation.

### 5.1.3 Impact of Visual Deprivation

Expect "Audio-only Group" compared to "Incongruent Group":

- **Lower Error**: No visual interference, more accurate localization.
- **Possibly Shorter Reaction Time**: No need for cross-modal integration, decision is more direct.

### 5.2 Theoretical Implications

### 5.2.1 Limits of Visual Dominance

Even in high-precision audio environments, visual dominance is strong enough to interfere with auditory judgment. This has important implications for virtual environment design: **Important auditory alarms cannot rely solely on spatial audio; they must be accompanied by visual cues.**

### 5.2.2 Inhibitory Control Cost under Cross-Modal Conflict

This study will quantify the cognitive interference and inhibitory control cost caused by "cross-modal spatial incongruency" in 3D spatial auditory contexts, expanding the application scope of multisensory integration research in immersive audio systems.

### 5.2.3 Potential of Ambisonics Technology

If the Audio-only group performs well, it will prove that high-order Ambisonics can serve as a foundation for visually impaired assistive technology, supporting precise auditory navigation.

### 5.3 Application Value

### 5.3.1 VR/AR Game Design

- **Multisensory Consistency Principle**: Designers should avoid unnecessary audio-visual inconsistencies.
- **Attention Guidance**: Use visual dominance to guide player attention.
- **Difficulty Design**: Cross-modal conflict can be used as a mechanism for high-difficulty levels.

### 5.3.2 Alarm System Design

- **Redundancy Design**: Important alarms should provide both visual and auditory cues.
- **Spatial Audio Limitations**: Should not overly rely on auditory localization.

### 5.3.3 Assistive Technology Development

- **Blind Navigation System**: High-order Ambisonics can serve as a spatial perception tool for the visually impaired.
- **Surgical Navigation**: Provide auditory guidance in visually restricted situations.

## VI. Research Limitations and Future Directions

### 6.1 Research Limitations

1. **Sample Limitation**: Subjects are mainly young adults, may not be generalizable to other age groups.
2. **Environment Limitation**: Laboratory environment may differ from real application scenarios.
3. **Stimulus Limitation**: Only used animal sounds, did not test other types of sounds (e.g., speech, environmental sounds).
4. **Time Limitation**: Did not explore the impact of long-term training on resistance to cross-modal conflict.

### 6.2 Future Research Directions

1. **Individual Difference Research**: Explore performance of special groups like musicians, visually impaired.
2. **Training Effect Research**: Whether long-term training can reduce the impact of visual interference.
3. **Stimulus Type Research**: Compare performance differences of different sound types (speech, music, environmental sounds).
4. **Real Scenario Verification**: Test system performance in outdoor or dynamic environments.

## VII. Research Schedule

### Phase 1: Preparation

- Complete literature review and theoretical framework.
- Build experimental system (hardware and software).
- Conduct Pilot Study and adjust parameters.

### Phase 2: Data Collection

- Recruit and screen subjects.
- Conduct formal experiment (30 subjects × 30 minutes).
- Real-time monitoring of data quality.

### Phase 3: Data Analysis

- Data cleaning and processing.
- Statistical analysis and hypothesis testing.
- Visualize results.

### Phase 4: Thesis Writing

- Write thesis draft.
- Accept advisor's suggestions and revise.
- Prepare for submission or oral defense.

## VIII. Expected Contributions

### 8.1 Academic Contributions

1. **Interdisciplinary Integration**: First to combine 3rd Order Ambisonics with cognitive psychology theories to establish a complete research framework.
2. **Theoretical Expansion**: Quantify inhibitory control costs and behavioral consequences of cross-modal spatial incongruency in 3D spatial auditory contexts.
3. **Methodological Innovation**: Provide a replicable experimental paradigm and data analysis process.

### 8.2 Practical Contributions

1. **Technical Evaluation**: Quantitatively evaluate the performance of high-order Ambisonics in cross-modal conflict situations.
2. **Design Guidelines**: Provide multisensory design principles for VR/AR developers.
3. **Assistive Technology**: Provide technical basis for the development of visually impaired assistive systems.

### 8.3 Social Contributions

Promote the development of accessibility technology, enhance spatial perception and mobility of the visually impaired, and promote social inclusion.

## IX. Reference Framework

This study will cite literature from the following fields:

### 9.1 Ambisonics and Spatial Audio

- High Order Ambisonics technology literature.
- Spatial audio localization accuracy research.
- HRTF and binaural hearing mechanisms.

### 9.2 Cognitive Psychology

- Multisensory Integration.
- Cross-modal conflict / Visual capture / Inhibitory control.
- Visual Dominance related research.
- Auditory Scene Analysis.

### 9.3 Human-Computer Interaction

- VR/AR user research.
- Multisensory interface design.
- Spatial interaction paradigms.

### 9.4 Neuroscience

- Neural mechanisms of cross-modal processing.
- Prefrontal inhibitory control function.
- Brain localization of sensory integration.

## X. Conclusion

This research proposal explores the impact of cross-modal conflict on auditory localization through rigorous experimental design, combining advanced acoustic technology and cognitive psychology theories. The research results not only have academic value but also provide practical guidelines for the VR/AR industry and assistive technology development.

By quantitatively analyzing the limits of visual dominance and the potential of high-order Ambisonics, this study will contribute new knowledge to the field of multisensory integration research and lay an empirical foundation for future cross-modal interface design.
