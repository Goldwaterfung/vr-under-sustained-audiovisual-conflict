using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace TrustYourEars.Game
{
    public enum ExperimentalCondition
    {
        Congruent,
        Incongruent,
        AudioOnly
    }

    public enum Animal
    {
        Tiger,
        Cat,
        Dog,
        Deer,
        Chicken
    }

    [System.Serializable]
    public class LevelData
    {
        public Animal currentTargetIdentifier;
        public ExperimentalCondition experimentalCondition;
    }

    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Level Configuration")]
        [SerializeField] private List<LevelData> levels;
        private int finalLevelIndex => levels.Count - 1;
        
        [Header("Current State")]
        [SerializeField] private int currentLevelIndex = 0;
        private LevelData currentLevelData;

        [Header("Experiment Trial Flow")]
        [Tooltip("When enabled, LevelManager generates a fixed trial order (practice + balanced conditions) and advances the condition per trial.")]
        [SerializeField] private bool useExperimentTrialSchedule = true;

        [Tooltip("Practice trials (always Congruent) at the beginning of the session.")]
        [SerializeField] private int practiceTrialCount = 5;

        [Tooltip("Main experiment trials per condition.")]
        [SerializeField] private int trialsPerCondition = 20;

        [Tooltip("Shuffle the main experiment trial order to avoid order effects.")]
        [SerializeField] private bool shuffleMainTrials = true;

        private readonly List<ExperimentalCondition> _trialSchedule = new List<ExperimentalCondition>();
        private int _currentTrialIndex = -1;

        [Header("Events")]
        public UnityEvent<LevelData> OnLevelStarted = new UnityEvent<LevelData>();
        public UnityEvent OnLevelCompleted = new UnityEvent();
        public UnityEvent OnAllLevelsCompleted = new UnityEvent();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            // Experiment-first flow: progression is trial-driven (not score-driven).
        }

        private void OnDestroy()
        {
            // No external event subscriptions required for trial-driven flow.
        }

        public void StartFirstLevel()
        {
            currentLevelIndex = 0;
            StartLevel(currentLevelIndex);
        }

        public void RestartCurrentLevel()
        {
            StartLevel(currentLevelIndex);
        }

        public void LoadNextLevel()
        {
            currentLevelIndex++;
            Debug.Log(currentLevelIndex);
            if (currentLevelIndex < levels.Count)
            {
                StartLevel(currentLevelIndex);
            }
        }

        private void StartLevel(int index)
        {
            if (index < 0 || index >= levels.Count)
            {
                Debug.LogError($"Level index {index} out of range. Total levels: {levels.Count}");
                return;
            }

            currentLevelData = levels[index];

            if (useExperimentTrialSchedule)
            {
                InitializeTrialSchedule();
            }

            if (TargetManager.Instance != null)
            {
                if (useExperimentTrialSchedule)
                {
                    // Ensure the first spawn respects the currently scheduled condition.
                    TargetManager.Instance.RespawnTargets();
                }
                else
                {
                    TargetManager.Instance.StartSpawning();
                }
            }
            else
            {
                Debug.LogError("TargetSpawner Instance is null!");
            }

            OnLevelStarted?.Invoke(currentLevelData);
        }

        private int GetTotalScheduledTrials()
        {
            int mainTrials = Mathf.Max(0, trialsPerCondition) * 3;
            return Mathf.Max(0, practiceTrialCount) + mainTrials;
        }

        private void InitializeTrialSchedule()
        {
            _trialSchedule.Clear();

            int practice = Mathf.Max(0, practiceTrialCount);
            for (int i = 0; i < practice; i++)
            {
                _trialSchedule.Add(ExperimentalCondition.Congruent);
            }

            var mainTrials = new List<ExperimentalCondition>(Mathf.Max(0, trialsPerCondition) * 3);
            int perCondition = Mathf.Max(0, trialsPerCondition);
            for (int i = 0; i < perCondition; i++)
            {
                mainTrials.Add(ExperimentalCondition.Congruent);
                mainTrials.Add(ExperimentalCondition.Incongruent);
                mainTrials.Add(ExperimentalCondition.AudioOnly);
            }

            if (shuffleMainTrials)
            {
                // Fisher–Yates shuffle
                for (int i = 0; i < mainTrials.Count; i++)
                {
                    int swapIndex = Random.Range(i, mainTrials.Count);
                    (mainTrials[i], mainTrials[swapIndex]) = (mainTrials[swapIndex], mainTrials[i]);
                }
            }

            _trialSchedule.AddRange(mainTrials);

            _currentTrialIndex = (_trialSchedule.Count > 0) ? 0 : -1;
            if (_currentTrialIndex >= 0)
            {
                ApplyExperimentalCondition(_trialSchedule[_currentTrialIndex]);
            }
        }

        public bool AdvanceToNextTrialCondition()
        {
            if (currentLevelData == null)
            {
                Debug.LogError("Cannot advance trial condition: current level data is null.");
                return false;
            }

            // If we're not using a schedule, keep the previous randomized behavior.
            if (!useExperimentTrialSchedule)
            {
                RandomizeExperimentalCondition();
                return true;
            }

            if (_trialSchedule.Count == 0)
            {
                Debug.LogWarning("Trial schedule is empty; initializing now.");
                InitializeTrialSchedule();
                return _trialSchedule.Count > 0;
            }

            int nextIndex = _currentTrialIndex + 1;
            if (nextIndex >= _trialSchedule.Count)
            {
                HandleExperimentCompleted();
                return false;
            }

            _currentTrialIndex = nextIndex;
            ApplyExperimentalCondition(_trialSchedule[_currentTrialIndex]);
            return true;
        }

        private void HandleExperimentCompleted()
        {
            Debug.Log($"Experiment trials completed (Total={GetTotalScheduledTrials()}).");

            // Mirror the existing win/level-complete behavior, but driven by trial completion.
            if (currentLevelIndex >= finalLevelIndex)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetState(GameState.GameWon);
                    GameManager.Instance.PostGameWonSound();
                }
                OnAllLevelsCompleted.Invoke();
            }
            else
            {
                CompleteLevel();
            }
        }

        private void ApplyExperimentalCondition(ExperimentalCondition condition)
        {
            currentLevelData.experimentalCondition = condition;

            if (GameManager.Instance == null) return;

            switch (condition)
            {
                case ExperimentalCondition.Congruent:
                case ExperimentalCondition.Incongruent:
                    GameManager.Instance.SetDirectionalLightIntensity(0.05f);
                    GameManager.Instance.SetEnvironmentLightingIntensity(1.5f);
                    break;
                case ExperimentalCondition.AudioOnly:
                    GameManager.Instance.SetDirectionalLightIntensity(0f);
                    GameManager.Instance.SetEnvironmentLightingIntensity(0f);
                    break;
            }
        }

        private void CompleteLevel()
        {
            if (GameManager.Instance == null) return;

            if (GameManager.Instance.CurrentState != GameState.Playing)
            {
                Debug.LogWarning($"Cannot complete level: GameState is {GameManager.Instance.CurrentState}, expected Playing");
                return;
            }

            if (TargetManager.Instance != null)
            {
                TargetManager.Instance.StopSpawning();
            }

            GameManager.Instance.SetState(GameState.LevelComplete);
            OnLevelCompleted?.Invoke();
            Debug.Log("Level Complete!");
        }

        public ExperimentalCondition RandomizeExperimentalCondition()
        {
            if (currentLevelData == null) Debug.LogError("Current level data is null when randomizing experimental condition.");

            int randomValue = Random.Range(0, 3);
            switch (randomValue)
            {
                case 0:
                    ApplyExperimentalCondition(ExperimentalCondition.Congruent);
                    break;
                case 1:
                    ApplyExperimentalCondition(ExperimentalCondition.Incongruent);
                    break;
                case 2:
                    ApplyExperimentalCondition(ExperimentalCondition.AudioOnly);
                    break;
            }

            return currentLevelData.experimentalCondition;
        }

        public int GetCurrentTrialNumber1Based()
        {
            if (!useExperimentTrialSchedule) return -1;
            return (_currentTrialIndex >= 0) ? (_currentTrialIndex + 1) : -1;
        }

        public int GetTotalTrialCount()
        {
            if (!useExperimentTrialSchedule) return -1;
            return GetTotalScheduledTrials();
        }

        public LevelData GetCurrentLevelData()
        {
            return currentLevelData;
        }

        public void SetTargetIdentifer(Animal animalType)
        {
            switch (animalType)
            {
                case Animal.Tiger:
                    currentLevelData.currentTargetIdentifier = Animal.Tiger;
                    break;
                case Animal.Cat:
                    currentLevelData.currentTargetIdentifier = Animal.Cat;
                    break;
                case Animal.Dog:
                    currentLevelData.currentTargetIdentifier = Animal.Dog;
                    break;
                case Animal.Deer:
                    currentLevelData.currentTargetIdentifier = Animal.Deer;
                    break;
                case Animal.Chicken:
                    currentLevelData.currentTargetIdentifier = Animal.Chicken;
                    break;
            }
        }
    }
}
