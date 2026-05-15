using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

namespace TrustYourEars.Game
{
    public class GameUIManager : MonoBehaviour
    {
        private bool isScoreMenuActive = false;
        [SerializeField] private GameObject scorePanel;

        [Header("Main Menu")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private Button startButton;

        [Header("Score Display")]
        [SerializeField] private TextMeshProUGUI trialText;
        [SerializeField] private TextMeshProUGUI targetMissionText;
        
        [Header("Statistics Display")]
        [SerializeField] private TextMeshProUGUI accuracyText;
        [SerializeField] private TextMeshProUGUI consecutiveHitsText;

        [Header("Level Complete Panel")]
        [SerializeField] private GameObject levelCompletePanel;
        [SerializeField] private TextMeshProUGUI levelCompleteScoreText;
        [SerializeField] private Button nextLevelButton;
        [SerializeField] private Button restartButton;

        [Header("Game Won Panel")]
        [SerializeField] private GameObject gameWonPanel;

        private bool eventsSubscribed = false;

        private void SubscribeEvents()
        {
            if (eventsSubscribed) return;

            bool levelManagerFound = LevelManager.Instance != null;
            bool targetManagerFound = TargetManager.Instance != null;

            if (levelManagerFound)
            {
                LevelManager.Instance.OnLevelStarted.AddListener(OnLevelStarted);
                LevelManager.Instance.OnLevelCompleted.AddListener(OnLevelCompleted);
                LevelManager.Instance.OnAllLevelsCompleted.AddListener(OnGameWon);
            }

            if (targetManagerFound)
            {
                TargetManager.Instance.OnTargetMissionTextUpdated.AddListener(UpdateTargetMissionText);
            }

            if (levelManagerFound && targetManagerFound)
            {
                eventsSubscribed = true;
            }
        }

        private void UnsubscribeEvents()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelStarted.RemoveListener(OnLevelStarted);
                LevelManager.Instance.OnLevelCompleted.RemoveListener(OnLevelCompleted);
                LevelManager.Instance.OnAllLevelsCompleted.RemoveListener(OnGameWon);
            }

            if (TargetManager.Instance != null)
            {
                TargetManager.Instance.OnTargetMissionTextUpdated.RemoveListener(UpdateTargetMissionText);
            }
            
            eventsSubscribed = false;
        }

        private void Start()
        {
            SubscribeEvents();

            // Setup Buttons
            if (startButton != null)
                startButton.onClick.AddListener(() => { if (GameManager.Instance?.StartGame() ?? false) mainMenuPanel.SetActive(false); });
            if (nextLevelButton != null)
                nextLevelButton.onClick.AddListener(() => GameManager.Instance.NextLevel());
            
            if (restartButton != null)
                restartButton.onClick.AddListener(() => GameManager.Instance.RestartLevel());

            UpdateAllUI();
        }

        private void OnEnable()
        {
            // Hide panels initially
            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);
            if (gameWonPanel != null)
                gameWonPanel.SetActive(false);

            // Show main menu/start button
            if (mainMenuPanel != null && GameManager.Instance != null)
            {
                mainMenuPanel.SetActive(true);
            }

            // Initial update
            UpdateAllUI();
        }

        private void OnDisable()
        {
            UnsubscribeEvents();
        }

        private void Update()
        {
            // Keep HUD updated in real-time (trial/condition only).
            UpdateExperimentHUD();
        }

        #region UI Updates

        private void UpdateAllUI()
        {
            UpdateExperimentHUD();
        }

        private void UpdateExperimentHUD()
        {
            int trial = (LevelManager.Instance != null) ? LevelManager.Instance.GetCurrentTrialNumber1Based() : -1;
            int total = (LevelManager.Instance != null) ? LevelManager.Instance.GetTotalTrialCount() : -1;
            var condition = (LevelManager.Instance != null && LevelManager.Instance.GetCurrentLevelData() != null)
                ? LevelManager.Instance.GetCurrentLevelData().experimentalCondition
                : ExperimentalCondition.Congruent;

            if (trialText != null)
            {
                trialText.text = (trial > 0 && total > 0) ? $"{trial}/{total}" : "N/A";
            }

            if (accuracyText != null) accuracyText.text = string.Empty;
            if (consecutiveHitsText != null) consecutiveHitsText.text = string.Empty;
        }

        public void UpdateTargetMissionText(Animal targetIdentifier)
        {
            if (targetMissionText != null)
            {
                switch (targetIdentifier)
                {
                    case Animal.Dog:
                        targetMissionText.text = "Find Dog!";
                        break;
                    case Animal.Cat:
                        targetMissionText.text = "Find Cat!";
                        break;
                    case Animal.Chicken:
                        targetMissionText.text = "Find Chicken!";
                        break;
                    case Animal.Deer:
                        targetMissionText.text = "Find Deer!";
                        break;
                    case Animal.Tiger:
                        targetMissionText.text = "Find Tiger!";
                        break;
                }
            }
        }

        #endregion

        #region Bonus Popup

        #endregion

        #region Level Events

        private void OnLevelStarted(LevelData levelData)
        {
            // Hide completion panels
            if (levelCompletePanel != null)
                levelCompletePanel.SetActive(false);
            if (gameWonPanel != null)
                gameWonPanel.SetActive(false);

            UpdateTargetMissionText(LevelManager.Instance.GetCurrentLevelData().currentTargetIdentifier);
        }

        private void OnLevelCompleted()
        {
            if (levelCompletePanel != null)
            {
                levelCompletePanel.SetActive(true);
                
                if (levelCompleteScoreText != null)
                    levelCompleteScoreText.text = "Session segment complete.";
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

        // GameOver panel is not used in experiment-first flow.

        #endregion

        # region Control UI Panels

        public void OnEnableMenu(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                isScoreMenuActive = !isScoreMenuActive;
                scorePanel.SetActive(isScoreMenuActive);
            }
        }

        # endregion
    }
}
