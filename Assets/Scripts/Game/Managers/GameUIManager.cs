using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace TrustYourEars.Game
{
    public class GameUIManager : MonoBehaviour
    {
        [Header("Score Display")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private TextMeshProUGUI livesText;
        [SerializeField] private TextMeshProUGUI multiplierText;
        [SerializeField] private TextMeshProUGUI targetMissionText;
        
        [Header("Statistics Display")]
        [SerializeField] private TextMeshProUGUI accuracyText;
        [SerializeField] private TextMeshProUGUI consecutiveHitsText;
        
        [Header("Level Info")]
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI thresholdText;
        
        [Header("Bonus Popup")]
        [SerializeField] private GameObject bonusPopupPrefab;
        [SerializeField] private Transform bonusPopupParent;
        [SerializeField] private float bonusPopupDuration = 2f;

        [Header("Floating Score")]
        [SerializeField] private GameObject floatingScorePrefab;
        [SerializeField] private Camera mainCamera;

        [Header("Level Complete Panel")]
        [SerializeField] private GameObject levelCompletePanel;
        [SerializeField] private TextMeshProUGUI levelCompleteScoreText;
        [SerializeField] private TextMeshProUGUI levelCompleteAccuracyText;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button mainMenuButton;

        [Header("Game Won Panel")]
        [SerializeField] private GameObject gameWonPanel;

        [Header("Game Over Panel")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button gameOverRestartButton;
        [SerializeField] private Button gameOverMainMenuButton;

        private void Start()
        {
            // Subscribe to events
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.OnScoreChanged.AddListener(UpdateScore);
                ScoreManager.Instance.OnLivesChanged.AddListener(UpdateLives);
                ScoreManager.Instance.OnMultiplierChanged.AddListener(UpdateMultiplier);
                ScoreManager.Instance.OnBonusAwarded.AddListener(ShowBonusPopup);
                ScoreManager.Instance.OnGameLost.AddListener(OnGameLost);
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStarted.AddListener(OnLevelStarted);
                LevelManager.Instance.OnLevelCompleted.AddListener(OnLevelCompleted);
                LevelManager.Instance.OnAllLevelsCompleted.AddListener(OnGameWon);
            }

            // Setup Buttons
            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(() => GameManager.Instance.NextLevel());
            
            if (restartButton != null)
                restartButton.onClick.AddListener(() => GameManager.Instance.RestartLevel());
            
            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMainMenu());

            if (gameOverRestartButton != null)
                gameOverRestartButton.onClick.AddListener(() => GameManager.Instance.RestartLevel());

            if (gameOverMainMenuButton != null)
                gameOverMainMenuButton.onClick.AddListener(() => GameManager.Instance.ReturnToMainMenu());

            // Hide panels initially
            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);
            if (gameWonPanel != null)
                gameWonPanel.SetActive(false);
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            // Get main camera
            if (mainCamera == null)
                mainCamera = Camera.main;

            // Initial update
            UpdateAllUI();
        }

        private void OnDestroy()
        {
            // Unsubscribe from events
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.OnScoreChanged.RemoveListener(UpdateScore);
                ScoreManager.Instance.OnLivesChanged.RemoveListener(UpdateLives);
                ScoreManager.Instance.OnMultiplierChanged.RemoveListener(UpdateMultiplier);
                ScoreManager.Instance.OnBonusAwarded.RemoveListener(ShowBonusPopup);
                ScoreManager.Instance.OnGameLost.RemoveListener(OnGameLost);
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStarted.RemoveListener(OnLevelStarted);
                LevelManager.Instance.OnLevelCompleted.RemoveListener(OnLevelCompleted);
                LevelManager.Instance.OnAllLevelsCompleted.RemoveListener(OnGameWon);
            }
        }

        private void Update()
        {
            // Update accuracy and consecutive hits in real-time
            UpdateStatistics();
        }

        #region UI Updates

        private void UpdateAllUI()
        {
            UpdateScore(ScoreManager.Instance != null ? ScoreManager.Instance.CurrentScore : 0);
            UpdateLives(ScoreManager.Instance != null ? ScoreManager.Instance.CurrentLives : 5);
            UpdateMultiplier(ScoreManager.Instance != null ? ScoreManager.Instance.CurrentMultiplier : 1f);
            UpdateStatistics();
        }

        private void UpdateScore(int score)
        {
            if (scoreText != null)
            {
                scoreText.text = $"Score: {score}";
            }
        }

        private void UpdateLives(int lives)
        {
            if (livesText != null)
            {
                livesText.text = $"Lives: {lives}";
                if (lives <= 1) livesText.color = Color.red;
                else livesText.color = Color.white;
            }
        }

        private void UpdateMultiplier(float multiplier)
        {
            if (multiplierText != null)
            {
                multiplierText.text = $"x{multiplier:F1}";
                
                // Color code multiplier
                if (multiplier >= 2.5f)
                    multiplierText.color = Color.red;
                else if (multiplier >= 2.0f)
                    multiplierText.color = Color.yellow;
                else if (multiplier >= 1.5f)
                    multiplierText.color = Color.green;
                else
                    multiplierText.color = Color.white;
            }
        }

        private void UpdateStatistics()
        {
            if (ScoreManager.Instance == null) return;

            if (accuracyText != null)
            {
                float accuracy = ScoreManager.Instance.GetAccuracy();
                accuracyText.text = $"Accuracy: {accuracy:F1}%";
            }

            if (consecutiveHitsText != null)
            {
                int consecutive = ScoreManager.Instance.ConsecutiveHits;
                consecutiveHitsText.text = $"Streak: {consecutive}";
            }
        }

        public void UpdateTargetMission(string targetIdentifier)
        {
            if (targetMissionText != null)
            {
                targetMissionText.text = $"Find the {targetIdentifier}!";
            }
        }

        #endregion

        #region Bonus Popup

        private void ShowBonusPopup(int points, string bonusType)
        {
            if (bonusPopupPrefab == null || bonusPopupParent == null) return;

            GameObject popup = Instantiate(bonusPopupPrefab, bonusPopupParent);
            TextMeshProUGUI popupText = popup.GetComponent<TextMeshProUGUI>();
            
            if (popupText != null)
            {
                popupText.text = $"{bonusType}\n+{points}";
            }

            Destroy(popup, bonusPopupDuration);
            Debug.Log($"Bonus Popup: {bonusType} +{points}");
        }

        public void ShowFloatingScore(Vector3 worldPosition, int points)
        {
            if (floatingScorePrefab == null || mainCamera == null) return;

            // Convert world position to screen position
            Vector3 screenPos = mainCamera.WorldToScreenPoint(worldPosition);
            
            GameObject floatingScore = Instantiate(floatingScorePrefab, transform);
            RectTransform rectTransform = floatingScore.GetComponent<RectTransform>();
            
            if (rectTransform != null)
            {
                rectTransform.position = screenPos;
            }

            TextMeshProUGUI scoreText = floatingScore.GetComponent<TextMeshProUGUI>();
            if (scoreText != null)
            {
                scoreText.text = points > 0 ? $"+{points}" : $"{points}";
                scoreText.color = points > 0 ? Color.green : Color.red;
            }

            Destroy(floatingScore, 1.5f);
        }

        #endregion

        #region Level Events

        private void OnLevelStarted(LevelData levelData)
        {
            // Hide completion panels
            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);
            if (gameWonPanel != null)
                gameWonPanel.SetActive(false);
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (levelText != null)
                levelText.text = $"Level {levelData.levelNumber}";
            
            if (thresholdText != null)
                thresholdText.text = $"Goal: {levelData.scoreThreshold}";

            UpdateTargetMission(levelData.targetIdentifier);
        }

        private void OnLevelCompleted()
        {
            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
                
                if (levelCompleteScoreText != null && ScoreManager.Instance != null)
                    levelCompleteScoreText.text = $"Score: {ScoreManager.Instance.CurrentScore}";
                
                if (levelCompleteAccuracyText != null && ScoreManager.Instance != null)
                    levelCompleteAccuracyText.text = $"Accuracy: {ScoreManager.Instance.GetAccuracy():F1}%";
            }
        }

        private void OnGameWon()
        {
            if (gameWonPanel != null)
            {
                gameWonPanel.SetActive(true);
            }

            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(false);
            }
        }

        private void OnGameLost()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
            
            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(false);
            }
        }

        #endregion
    }
}
