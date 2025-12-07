using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace TrustYourEars.Game
{
    [System.Serializable]
    public class LevelData
    {
        public int levelNumber;
        public int scoreThreshold;
        public string targetIdentifier;
        public float timeLimit = 60f;
    }

    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Level Configuration")]
        [SerializeField] private List<LevelData> levels;
        
        [Header("Current State")]
        [SerializeField] private int currentLevelIndex = 0;
        private LevelData currentLevelData;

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
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.OnScoreChanged.AddListener(CheckLevelProgress);
            }
        }

        private void OnDestroy()
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.OnScoreChanged.RemoveListener(CheckLevelProgress);
            }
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
            if (currentLevelIndex < levels.Count)
            {
                StartLevel(currentLevelIndex);
            }
            else
            {
                // Game Won
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetState(GameState.GameWon);
                }
                OnAllLevelsCompleted?.Invoke();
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
            
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.ResetScore();
            }

            if (TargetSpawner.Instance != null)
            {
                TargetSpawner.Instance.StartSpawning(currentLevelData.targetIdentifier);
            }
            else
            {
                Debug.LogError("TargetSpawner Instance is null!");
            }

            OnLevelStarted?.Invoke(currentLevelData);
            Debug.Log($"Starting Level {currentLevelData.levelNumber}");
        }

        private void CheckLevelProgress(int currentScore)
        {
            if (currentLevelData == null) return;

            if (currentScore >= currentLevelData.scoreThreshold)
            {
                CompleteLevel();
            }
        }

        private void CompleteLevel()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing)
            {
                if (TargetSpawner.Instance != null)
                {
                    TargetSpawner.Instance.StopSpawning();
                }

                GameManager.Instance.SetState(GameState.LevelComplete);
                OnLevelCompleted?.Invoke();
                Debug.Log("Level Complete!");
            }
        }

        public LevelData GetCurrentLevelData()
        {
            return currentLevelData;
        }
    }
}
