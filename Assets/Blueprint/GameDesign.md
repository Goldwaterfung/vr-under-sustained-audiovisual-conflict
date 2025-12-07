# Game Design Document: Trust Your Ears

## 1. Introduction
**Trust Your Ears** is a VR game designed to train players to rely on their auditory senses over their visual perception. By creating a dissonance between what the player sees and what they hear, the game challenges the brain's natural tendency to prioritize visual information.

## 2. Core Concept
The fundamental rule of the game is: **"The Sound is the Truth. The Vision is a Lie."**

*   **Goal:** Achieve the highest score possible by identifying and hitting "Real Target" objects.
*   **Method:** Use VR Hand Tracking to cast a ray (shoot) at the correct targets.
*   **The Twist:** Objects appear visually as one thing (e.g., a Dog) but sound like another (e.g., a Tiger). The player is given a target sound (e.g., "Find the Tiger"). They must shoot the object emitting the Tiger sound, even if it looks like a Dog.

## 3. Gameplay Mechanics

### 3.1 Player Interaction
*   **Input:** VR Hand Tracking.
*   **Action:** Raycast "Shooting" from the hand.
*   **Feedback:**
    *   *Hit Correct Target:* Positive sound, score increase, visual particle effect.
    *   *Hit Wrong Target:* Negative sound, score penalty (optional), "Fake" visual glitch effect.

### 3.2 The Deception System
*   **Real Target:** Emits the correct target sound. Visually disguised as a different object.
*   **Fake Target (Distractor):** Visually looks like the target (or something else) but emits the wrong sound or no sound.
    *   *Example:* If the target is "Tiger", a Fake Target might look like a Tiger but meow like a Cat.

### 3.3 Progression
*   **Score Threshold:** Each level requires a specific score to unlock the next.
*   **Winning:** Completing all 3 levels.

## 4. Object Hierarchy & Logic

As per the specific design requirement, the game objects are structured to separate the visual mesh from the logical target and audio source.

### 4.1 Hierarchy Structure
```mermaid
graph TD
    A[Visual Mesh Object e.g., Dog Mesh] --> B[Target Object Logic & Collider]
    B --> C[Sound Child Object e.g., Tiger Audio]
```

*   **Visual Mesh (Parent):** The visible 3D model (e.g., Dog). This moves in the world.
*   **Target Object (Child):** The logical entity containing the `Collider` and `TargetScript`. This is what the Raycast must hit.
*   **Sound Object (Grandchild):** The `AudioSource` emitting the spatial sound (e.g., Tiger Roar).

### 4.2 Example Scenario
*   **Mission:** "Find the Tiger"
*   **Object A (The Target):**
    *   Visual: Dog Mesh
    *   Audio: Tiger Roar
    *   *Action:* SHOOT THIS.
*   **Object B (The Decoy):**
    *   Visual: Tiger Mesh
    *   Audio: Cat Meow
    *   *Action:* IGNORE THIS.

## 5. Level Design

### Level 1: The Awakening
*   **Goal:** Tutorialize the mechanic.
*   **Environment:** Quiet, low distraction.
*   **Complexity:**
    *   Few objects (3-5 active).
    *   Distinct sounds (e.g., Lion vs. Bird).
    *   Slow movement or stationary objects.
*   **Threshold:** 500 Points.

### Level 2: The Confusion
*   **Goal:** Test focus.
*   **Environment:** Noisier background.
*   **Complexity:**
    *   More objects (5-10 active).
    *   Similar sounds (e.g., different types of birds or engines).
    *   Moving targets.
    *   Introduction of "Visual Baits" (objects that look exactly like the target but are silent).
*   **Threshold:** 1500 Points.

### Level 3: The Mastery
*   **Goal:** Ultimate auditory trust.
*   **Environment:** Complex, reverb-heavy or chaotic.
*   **Complexity:**
    *   Many objects (10+).
    *   Fast movement.
    *   "Mimic" objects (sound switches occasionally).
    *   High density of visual fakes.
*   **Threshold:** 3000 Points (Win Game).

## 6. Reward System Architecture

### 6.1 Scoring Mechanics

#### 6.1.1 Base Points
*   **Correct Hit (Real Target):** +100 points
*   **Incorrect Hit (Fake Target):** -50 points
*   **Miss (No Hit):** 0 points

#### 6.1.2 Multiplier System
*   **Consecutive Hits:** Each correct hit in succession increases the multiplier
    *   1st Hit: x1.0
    *   2nd Hit: x1.5
    *   3rd Hit: x2.0
    *   4th+ Hit: x2.5 (cap)
*   **Multiplier Reset:** Any incorrect hit or miss after 3 seconds resets multiplier to x1.0

#### 6.1.3 Bonus Points
*   **Speed Bonus:** Hit within 2 seconds of target spawn: +50 points
*   **Precision Bonus:** Hit center of collider (headshot equivalent): +25 points
*   **Auditory Focus Bonus:** No incorrect hits in 30 seconds: +200 points
*   **Level Completion Bonus:** 
    *   Level 1: +500 points
    *   Level 2: +1000 points
    *   Level 3: +2000 points

### 6.2 Progression & Unlock System

#### 6.2.1 Level Requirements
| Level | Unlock Score | Stars (Optional) |
|-------|--------------|------------------|
| Level 1 | 0 (Default) | ⭐ 500 / ⭐⭐ 750 / ⭐⭐⭐ 1000 |
| Level 2 | 500 | ⭐ 1500 / ⭐⭐ 2000 / ⭐⭐⭐ 2500 |
| Level 3 | 2000 | ⭐ 3000 / ⭐⭐ 4000 / ⭐⭐⭐ 5000 |

#### 6.2.2 Unlockable Content
*   **Visual Customization:**
    *   New hand trail colors (5 variants)
    *   Hit particle effects (3 types: Fire, Ice, Lightning)
*   **Audio Customization:**
    *   Success sound variations (3 packs)
    *   Background ambience themes (3 environments)
*   **Gameplay Modifiers (Post-Game):**
    *   "Pure Darkness" mode: Visual mesh completely invisible
    *   "Echo Location" mode: Sound pulses at intervals
    *   "Speed Demon" mode: All targets move 2x faster

### 6.3 Feedback Systems

#### 6.3.1 Visual Feedback
*   **Correct Hit:**
    *   Green particle burst at hit location
    *   Target mesh dissolves with glow effect
    *   Score popup (+points) floats upward
    *   Screen edge subtle green pulse
*   **Incorrect Hit:**
    *   Red glitch effect on target
    *   Screen shake (subtle)
    *   Score popup (-points) with red color
    *   Target mesh flickers revealing "fake" texture

#### 6.3.2 Audio Feedback
*   **Correct Hit:**
    *   Satisfying "ding" or chime (musical note)
    *   Target sound fades out smoothly
    *   Spatial success sound from hit location
*   **Incorrect Hit:**
    *   Discordant "buzz" or "error" sound
    *   Jarring stop of target sound
*   **Multiplier Milestones:**
    *   x1.5: Light ascending tone
    *   x2.0: Medium ascending chord
    *   x2.5: Full triumphant chord

#### 6.3.3 Haptic Feedback
*   **Correct Hit:** Short pulse (150ms)
*   **Incorrect Hit:** Double pulse with vibration (200ms)
*   **Level Complete:** Rhythmic celebration pattern (1 second)

### 6.4 Analytics & Tracking

#### 6.4.1 Session Metrics
*   Total shots fired
*   Accuracy percentage (hits/total shots)
*   Average reaction time
*   Highest multiplier achieved
*   Total playtime per level

#### 6.4.2 Performance Indicators
*   **Auditory Reliance Score:** Ratio of correct audiovisual conflicts resolved
*   **Visual Resistance Score:** How often player ignores visual baits
*   **Improvement Curve:** Score progression across attempts

#### 6.4.3 Leaderboard Categories
*   Highest single-level score
*   Fastest level completion time
*   Highest accuracy percentage
*   Most consecutive correct hits (global record)

## 7. Detailed Level Design

### 7.1 Level 1: The Awakening

#### 7.1.1 Environment
*   **Setting:** Peaceful forest clearing at dawn
*   **Lighting:** Soft, warm directional light
*   **Ambient Audio:** Gentle wind, distant birds (non-target)

#### 7.1.2 Target Configuration
*   **Active Targets:** 3-5 simultaneously
*   **Spawn Rate:** 1 new target every 5 seconds
*   **Movement:** Stationary or slow orbit (0.5 m/s)
*   **Sound Categories:**
    *   Large Animals: Lion, Elephant, Bear
    *   Small Animals: Dog, Cat, Bird
    *   (Distinct, non-overlapping frequencies)

#### 7.1.3 Difficulty Curve
*   **Phase 1 (0-200 pts):** 2 targets, 100% real targets, no fakes
*   **Phase 2 (200-400 pts):** 3 targets, 1 fake introduced
*   **Phase 3 (400-500 pts):** 4-5 targets, 2 fakes, slow movement begins

#### 7.1.4 Tutorial Elements
*   **Popup Instructions:**
    *   "Listen carefully to find the [Target Sound]"
    *   "Trust your ears, not your eyes"
    *   "Shoot the object making the correct sound"
*   **Visual Indicators (First 3 targets only):**
    *   Sound waves emanating from audio source
    *   Optional: Highlight real target on first attempt

### 7.2 Level 2: The Confusion

#### 7.2.1 Environment
*   **Setting:** Peaceful forest clearing at dawn
*   **Lighting:** Soft, dark light
*   **Ambient Audio:** Gentle wind, distant birds (non-target)

#### 7.2.2 Target Configuration
*   **Active Targets:** 5-10 simultaneously
*   **Spawn Rate:** 1 new target every 3 seconds
*   **Movement:** Moderate speed (1-2 m/s), predictable paths
*   **Sound Categories:**
    *   Similar Animals: Different bird species, various dog breeds
    *   Mechanical: Engine types, machine sounds
    *   (Overlapping frequency ranges, requires focus)

#### 7.2.3 Difficulty Curve
*   **Phase 1 (500-1000 pts):** 5 targets, 50% fakes, moderate movement
*   **Phase 2 (1000-1500 pts):** 7 targets, introduce silent "visual baits"
*   **Phase 3 (1500-2000 pts):** 10 targets, 60% fakes, erratic movement patterns

#### 7.2.4 New Mechanics
*   **Silent Visual Baits:** Objects that look like target but emit no sound
*   **Sound Occlusion:** Buildings/obstacles dampen sound realistically
*   **Dynamic Target Assignment:** Target sound changes every 30 seconds

### 7.3 Level 3: The Mastery

#### 7.3.1 Environment
*    **Setting:** Peaceful forest clearing at dawn
*   **Lighting:** Dynamic, strobing, intentionally disorienting
*   **Ambient Audio:** Complex reverb, multiple sound sources, echo effects

#### 7.3.2 Target Configuration
*   **Active Targets:** 10-15 simultaneously
*   **Spawn Rate:** 1 new target every 2 seconds
*   **Movement:** Fast (2-4 m/s), unpredictable teleportation
*   **Sound Categories:**
    *   Synthetic: Beeps, tones, electronic sounds (very similar)
    *   Morphed Natural: Pitched/processed animal sounds
    *   Hybrid: Combinations of multiple sounds

#### 7.3.3 Difficulty Curve
*   **Phase 1 (2000-2500 pts):** 10 targets, "Mimic" targets introduced (sound switches mid-life)
*   **Phase 2 (2500-3000 pts):** 12 targets, visual decoys actively chase player
*   **Phase 3 (3000-4000 pts):** 15 targets, complete visual chaos, pure audio navigation required

#### 7.3.4 Advanced Mechanics
*   **Mimic Targets:** Sound switches between correct/incorrect every 3-5 seconds
*   **Phantom Targets:** Visual holograms with no collision or sound
*   **Sound Trails:** Multiple delayed echoes create false directional cues
*   **Time Pressure:** Targets despawn after 8 seconds (faster than previous levels)

### 7.4 Cross-Level Systems

#### 7.4.1 Adaptive Difficulty
*   **Performance Tracking:** System monitors accuracy and reaction time
*   **Dynamic Adjustment:**
    *   If accuracy < 40%: Reduce fake targets by 20%
    *   If accuracy > 80%: Increase spawn rate by 25%
    *   If no progress in 3 minutes: Offer hint system

#### 7.4.2 Hint System (Optional)
*   **Cost:** -100 points per use
*   **Effect:** Highlights audio source child object for 3 seconds
*   **Cooldown:** 20 seconds between uses

#### 7.4.3 Practice Mode
*   **Unlock:** After first attempt at any level
*   **Features:**
    *   No score penalties
    *   Unlimited time
    *   Adjustable difficulty sliders
    *   Isolated sound testing arena

## 8. Technical Requirements
*   **Platform:** Unity VR (Oculus/Meta Quest or OpenXR).
*   **Audio:** HRTF / Spatial Audio enabled is critical for directionality.
*   **Input:** Hand Tracking support (OVRHand or XR Hands).
