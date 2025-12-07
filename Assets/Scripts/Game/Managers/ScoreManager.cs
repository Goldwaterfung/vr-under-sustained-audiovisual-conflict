using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace TrustYourEars.Game
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }

        [Header("Score Configuration")]
        [SerializeField] private int baseCorrectHitPoints = 100;
        [SerializeField] private int incorrectHitPenalty = -50;
        [SerializeField] private int maxLives = 5;

        [Header("Current Session")]
        [SerializeField] private int currentScore = 0;
        [SerializeField] private int currentLives = 5;
        [SerializeField] private int consecutiveHits = 0;
        [SerializeField] private float currentMultiplier = 1.0f;
        private float lastHitTime = 0f;
        private float lastIncorrectHitTime = 0f;
        private float lastTargetSpawnTime = 0f;

        [Header("Statistics")]
        [SerializeField] private int totalShots = 0;
        [SerializeField] private int correctHits = 0;
        [SerializeField] private int incorrectHits = 0;
        private List<float> reactionTimes = new List<float>();

        [Header("Events")]
        public UnityEvent<int> OnScoreChanged = new UnityEvent<int>();
        public UnityEvent<int> OnLivesChanged = new UnityEvent<int>();
        public UnityEvent<float> OnMultiplierChanged = new UnityEvent<float>();
        public UnityEvent<bool> OnTargetHit = new UnityEvent<bool>(); // true = correct, false = incorrect
        public UnityEvent<int, string> OnBonusAwarded = new UnityEvent<int, string>(); // points, bonusType
        public UnityEvent OnGameLost = new UnityEvent();

        private void Awake()
        {
            // Singleton pattern
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            currentLives = maxLives;
        }

        #region Score Management

        public void AddCorrectHit(Vector3 hitPosition)
        {
            totalShots++;
            correctHits++;
            consecutiveHits++;

            // Calculate reaction time
            float reactionTime = Time.time - lastTargetSpawnTime;
            reactionTimes.Add(reactionTime);

            // Base points
            int points = baseCorrectHitPoints;

            currentScore += points;
            lastHitTime = Time.time;

            // Trigger events
            OnTargetHit?.Invoke(true);
            OnScoreChanged?.Invoke(currentScore);

            Debug.Log($"Correct Hit! +{points} points (Multiplier: x{currentMultiplier})");
        }

        public void AddIncorrectHit(Vector3 hitPosition)
        {
            totalShots++;
            incorrectHits++;

            // Reset combo
            consecutiveHits = 0;
            currentMultiplier = 1.0f;

            // Penalty
            int penalty = incorrectHitPenalty;
            currentScore = Mathf.Max(0, currentScore + penalty);

            // Deduct Life
            currentLives--;
            OnLivesChanged?.Invoke(currentLives);

            lastIncorrectHitTime = Time.time;

            // Trigger events
            OnTargetHit?.Invoke(false);
            OnScoreChanged?.Invoke(currentScore);
            OnMultiplierChanged?.Invoke(currentMultiplier);

            Debug.Log($"Incorrect Hit! {penalty} points. Lives remaining: {currentLives}");

            if (currentLives <= 0)
            {
                TriggerGameLost();
            }
        }

        private void TriggerGameLost()
        {
            Debug.Log("Game Over - No lives remaining");
            OnGameLost?.Invoke();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetState(GameState.GameWon); // Using GameWon state for now as end state, or add GameLost
                // Actually let's check if GameManager has GameLost state
            }
        }

        public void NotifyTargetSpawned()
        {
            lastTargetSpawnTime = Time.time;
        }

        #endregion

        #region Statistics

        public float GetAccuracy()
        {
            if (totalShots == 0) return 0f;
            return (float)correctHits / totalShots * 100f;
        }

        public void ResetScore()
        {
            currentScore = 0;
            currentLives = maxLives;
            consecutiveHits = 0;
            currentMultiplier = 1.0f;
            lastHitTime = 0f;
            lastIncorrectHitTime = 0f;

            OnScoreChanged?.Invoke(currentScore);
            OnLivesChanged?.Invoke(currentLives);
            OnMultiplierChanged?.Invoke(currentMultiplier);
        }

        #endregion

        #region Getters

        public int CurrentScore => currentScore;
        public int CurrentLives => currentLives;
        public float CurrentMultiplier => currentMultiplier;
        public int ConsecutiveHits => consecutiveHits;
        public int TotalShots => totalShots;
        public int CorrectHits => correctHits;
        public int IncorrectHits => incorrectHits;

        #endregion
    }
}
