# Game Logic System: Trust Your Ears

## 1. Core Systems Architecture

### 1.1 System Overview
```
GameManager
├── LevelManager
├── ScoreManager
├── TargetSpawner
└── PlayerController
```

## 2. GameManager (Singleton)

### 2.1 Responsibilities
- Centralized game state management
- Level transition coordination
- Score threshold validation
- Game win/lose conditions
- Persistent data handling

### 2.2 Key Properties
```csharp
// Game State
enum GameState { MainMenu, Playing, Paused, LevelComplete, GameWon }
GameState currentState

// Level Management
int currentLevel (1-3)
int[] levelThresholds = {500, 1500, 3000}
bool[] levelUnlocked = {true, false, false}

// Session Data
int totalScore
float sessionStartTime
Dictionary<int, int> levelHighScores
```

### 2.3 Key Methods
```csharp
void StartLevel(int levelNumber)
void CompleteLevel(int finalScore)
void UnlockNextLevel()
void CheckWinCondition()
void PauseGame()
void ResumeGame()
void RestartLevel()
void ReturnToMainMenu()
```

### 2.4 State Machine Logic
```
MainMenu → [Start Level] → Playing
Playing → [Pause] → Paused
Paused → [Resume] → Playing
Playing → [Score >= Threshold] → LevelComplete
LevelComplete → [Next Level] → Playing
LevelComplete → [Level 3 Complete] → GameWon
```

## 3. LevelManager

### 3.1 Base Level Controller

#### 3.1.1 Shared Properties
```csharp
// Configuration
int maxActiveTargets
float spawnInterval
float targetLifespan
string[] availableVisualMeshes

// Runtime State
List<GameObject> activeTargets
string currentTargetIdentifier
float nextSpawnTime
int targetsSpawned
int correctHitsThisLevel
int incorrectHitsThisLevel
```

#### 3.1.2 Core Methods
```csharp
void Initialize()
void StartLevel()
void Update()
    - CheckSpawnTimer()
    - UpdateActiveTargets()
    - CheckLevelCompletion()
void SpawnTarget()
void SetNewTargetMission()
void CleanupLevel()
```

#### 3.1.3 Spawn Logic Flow
```
1. Check if maxActiveTargets not exceeded
2. Determine spawn position (valid zone)
3. Select random visual mesh
4. Determine if Real or Fake target (probability-based)
5. If Real: Assign currentTargetIdentifier + decoy mesh
6. If Fake: Assign wrong identifier + matching or decoy mesh
7. Instantiate hierarchy: Mesh → TargetLogic → (Audio handled separately)
8. Add to activeTargets list
9. Schedule despawn timer
```
## 4. TargetScript (Attached to Target Object)

### 4.1 Properties
```csharp
// Identity
bool isRealTarget
string assignedIdentifier
GameObject visualMeshParent

// Collision
Collider targetCollider
bool hasBeenHit = false

// Movement
Vector3 movementDirection
float movementSpeed
MovementPattern movementType // Stationary, Orbit, Linear, Erratic

// Lifespan
float spawnTime
float lifespanDuration
```

### 4.2 Initialization
```csharp
void Initialize(bool isReal, string identifier, GameObject mesh)
    isRealTarget = isReal
    assignedIdentifier = identifier
    visualMeshParent = mesh
    
    // Audio initialization handled separately
    
    spawnTime = Time.time
```

### 4.3 Update Logic
```csharp
void Update()
    // Check lifespan
    if (Time.time - spawnTime >= lifespanDuration)
        DespawnTarget()
    
    // Handle movement
    switch (movementType)
        case Stationary: break
        case Orbit: OrbitMovement()
        case Linear: LinearMovement()
        case Erratic: ErraticMovement()
```

## 5. ScoreManager (Singleton)

### 5.1 Properties
```csharp
// Current Session
int currentScore = 0
int consecutiveHits = 0
float currentMultiplier = 1.0f
float lastHitTime = 0f

// Multiplier Thresholds
float[] multiplierLevels = {1.0f, 1.5f, 2.0f, 2.5f}
int[] hitRequirements = {1, 2, 3, 4}

// Timers
float lastIncorrectHitTime = 0f
float auditoryFocusBonusTimer = 0f
const float AUDITORY_FOCUS_DURATION = 30f

// Statistics
int totalShots = 0
int correctHits = 0
int incorrectHits = 0
List<float> reactionTimes = new List<float>()
```

### 5.2 Scoring Methods

#### 5.2.1 Correct Hit Processing
```csharp
void AddCorrectHit(Vector3 hitPosition)
    totalShots++
    correctHits++
    consecutiveHits++
    
    // Calculate reaction time
    float reactionTime = Time.time - lastTargetSpawnTime
    reactionTimes.Add(reactionTime)
    
    // Base points
    int points = 100
    
    // Apply multiplier
    UpdateMultiplier()
    points = Mathf.RoundToInt(points * currentMultiplier)
    
    // Speed bonus
    if (reactionTime < 2.0f)
        points += 50
        ShowBonusPopup("Speed Bonus +50")
    
    // Precision bonus (check if hit was near center)
    if (IsPrecisionHit(hitPosition))
        points += 25
        ShowBonusPopup("Precision Bonus +25")
    
    // Auditory focus bonus
    CheckAuditoryFocusBonus()
    
    currentScore += points
    lastHitTime = Time.time
    
    // Update UI
    UpdateScoreDisplay()
    ShowFloatingScore(hitPosition, points)
```

#### 5.2.2 Incorrect Hit Processing
```csharp
void AddIncorrectHit(Vector3 hitPosition)
    totalShots++
    incorrectHits++
    
    // Reset combo
    consecutiveHits = 0
    currentMultiplier = 1.0f
    
    // Reset auditory focus timer
    auditoryFocusBonusTimer = 0f
    
    // Penalty
    int penalty = -50
    currentScore = Mathf.Max(0, currentScore + penalty)
    
    lastIncorrectHitTime = Time.time
    
    UpdateScoreDisplay()
    ShowFloatingScore(hitPosition, penalty)
```

#### 5.2.3 Multiplier Logic
```csharp
void UpdateMultiplier()
    // Check if multiplier should reset (3 seconds since last hit)
    if (Time.time - lastHitTime > 3.0f)
        consecutiveHits = 0
        currentMultiplier = 1.0f
        return
    
    // Update multiplier based on consecutive hits
    for (int i = hitRequirements.Length - 1; i >= 0; i--)
        if (consecutiveHits >= hitRequirements[i])
            float newMultiplier = multiplierLevels[i]
            if (newMultiplier > currentMultiplier)
                currentMultiplier = newMultiplier
                PlayMultiplierSound(i)
                ShowMultiplierEffect(i)
            break
```

### 5.3 Analytics Methods
```csharp
float GetAccuracy()
    if (totalShots == 0) return 0f
    return (float)correctHits / totalShots * 100f

float GetAverageReactionTime()
    if (reactionTimes.Count == 0) return 0f
    return reactionTimes.Average()

int GetHighestMultiplier()
    // Track throughout session
    return highestMultiplierAchieved

float GetAuditoryRelianceScore()
    // Ratio of correct audio-visual conflicts resolved
    return (float)correctHits / (correctHits + incorrectHits)
```

## 6. PlayerController

### 6.1 Properties
```csharp
// Hand Tracking
OVRHand rightHand
OVRHand leftHand
bool isRightHandActive
bool isLeftHandActive

// Raycast
LineRenderer rayLine
float rayMaxDistance = 50f
LayerMask targetLayer

// Input
bool isPinching = false
bool wasPinchingLastFrame = false

// Feedback
ParticleSystem handTrailEffect
```

### 6.2 Update Logic
```csharp
void Update()
    // Determine active hand
    UpdateActiveHand()
    
    // Check for shoot input (pinch gesture)
    bool currentPinch = CheckPinchGesture()
    
    // Detect pinch press (transition from not pinching to pinching)
    if (currentPinch && !wasPinchingLastFrame)
        FireRaycast()
    
    wasPinchingLastFrame = currentPinch
    
    // Update visual ray
    UpdateRayVisual()
```

## 7. Adaptive Difficulty System

### 7.1 Performance Tracking
```csharp
class PerformanceTracker
    Queue<bool> recentHits = new Queue<bool>(20) // Last 20 shots
    float trackingWindow = 180f // 3 minutes
    float windowStartTime
    
    float GetRecentAccuracy()
        if (recentHits.Count == 0) return 0.5f
        return recentHits.Count(h => h) / (float)recentHits.Count
    
    void RecordHit(bool wasCorrect)
        recentHits.Enqueue(wasCorrect)
        if (recentHits.Count > 20)
            recentHits.Dequeue()
```

## 8. Hint System

### 8.1 Properties
```csharp
bool hintSystemUnlocked = false
bool hintActive = false
float hintCooldown = 20f
float lastHintTime = 0f
int hintCost = -100
GameObject currentHighlightedTarget
```

### 8.2 Hint Logic
```csharp
void ActivateHint()
    if (Time.time - lastHintTime < hintCooldown)
        ShowCooldownMessage()
        return
    
    // Deduct points
    ScoreManager.Instance.AddScore(hintCost)
    
    // Find real target
    TargetScript realTarget = FindRealTarget()
    if (realTarget != null)
        HighlightTarget(realTarget.gameObject, 3.0f)
    
    lastHintTime = Time.time

void HighlightTarget(GameObject targetObject, float duration)
    // Create visual indicator (glowing sphere)
    GameObject indicator = InstantiateHighlightSphere(targetObject.transform.position)
    Destroy(indicator, duration)
```

## 10. Event System

### 10.1 Game Events
```csharp
// Define events
public static event Action<int> OnScoreChanged
public static event Action<float> OnMultiplierChanged
public static event Action<int> OnLevelComplete
public static event Action OnGameWon
public static event Action<bool> OnTargetHit // true = correct, false = incorrect
public static event Action<string> OnNewTargetMission

// Invoke events
void UpdateScore(int newScore)
    currentScore = newScore
    OnScoreChanged?.Invoke(currentScore)
```

### 10.2 Event Listeners (UI Updates)
```csharp
void OnEnable()
    ScoreManager.OnScoreChanged += UpdateScoreUI
    ScoreManager.OnMultiplierChanged += UpdateMultiplierUI
    GameManager.OnLevelComplete += ShowLevelCompletePanel

void OnDisable()
    ScoreManager.OnScoreChanged -= UpdateScoreUI
    ScoreManager.OnMultiplierChanged -= UpdateMultiplierUI
    GameManager.OnLevelComplete -= ShowLevelCompletePanel
```

## 11. Gameplay Loop Summary

### 11.1 Level Start Sequence
```
1. GameManager.StartLevel(levelNumber)
2. LevelController.Initialize()
3. ScoreManager.ResetLevelStats()
4. TargetSpawner.StartSpawning()
5. UI displays target mission
6. Player begins shooting
```

### 11.2 Frame-by-Frame Logic
```
Every Frame:
1. PlayerController checks for pinch gesture
2. If pinch detected → FireRaycast()
3. Raycast hits TargetScript
4. TargetScript.OnRaycastHit() called
5. ScoreManager processes hit (correct/incorrect)
6. Feedback systems triggered (visual, haptic)
7. UI updated
8. LevelController spawns new targets based on timer
9. Check if level completion conditions met
```

### 11.3 Level Completion Sequence
```
1. ScoreManager detects score >= threshold
2. LevelController.CleanupLevel()
3. GameManager.CompleteLevel()
4. Add level completion bonus
5. Check if next level should unlock
6. Show level complete UI
7. If Level 3 complete → GameManager.CheckWinCondition()
8. Save progress
```

## 12. Performance Optimization

### 12.1 Object Pooling
```csharp
class TargetPool
    Queue<GameObject> inactiveTargets = new Queue<GameObject>()
    int poolSize = 20
    
    GameObject GetTarget()
        if (inactiveTargets.Count > 0)
            GameObject target = inactiveTargets.Dequeue()
            target.SetActive(true)
            return target
        else
            return InstantiateNewTarget()
    
    void ReturnTarget(GameObject target)
        target.SetActive(false)
        inactiveTargets.Enqueue(target)
```

## 13. Testing & Debugging

### 13.1 Debug Commands
```csharp
#if UNITY_EDITOR
void Update()
    // Skip to next level
    if (Input.GetKeyDown(KeyCode.N))
        GameManager.Instance.StartLevel(currentLevel + 1)
    
    // Add 500 points
    if (Input.GetKeyDown(KeyCode.P))
        ScoreManager.Instance.AddScore(500)
    
    // Highlight all real targets
    if (Input.GetKeyDown(KeyCode.H))
        DebugHighlightRealTargets()
    
    // Toggle god mode (all hits are correct)
    if (Input.GetKeyDown(KeyCode.G))
        godMode = !godMode
#endif
```
