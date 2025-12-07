using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrustYourEars.Game
{
    public enum GameState
    {
        MainMenu,
        Playing,
        LevelComplete,
        GameWon,
        GameLost,
        Paused
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public GameState CurrentState { get; private set; }

        [SerializeField] private bool autoStartGame = true;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.OnGameLost.AddListener(GameOver);
            }

            if (autoStartGame)
            {
                Invoke(nameof(StartGame), 0.5f); // Small delay to ensure other systems are ready
            }
        }

        public void StartGame()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.StartFirstLevel();
            }
            SetState(GameState.Playing);
        }

        public void RestartLevel()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.RestartCurrentLevel();
            }
            SetState(GameState.Playing);
        }

        public void NextLevel()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LoadNextLevel();
            }
            SetState(GameState.Playing);
        }

        public void ReturnToMainMenu()
        {
            SetState(GameState.MainMenu);
            // Assuming scene 0 is MainMenu or by name
            SceneManager.LoadScene(0); 
        }

        public void GameOver()
        {
            SetState(GameState.GameLost);
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
            switch (newState)
            {
                case GameState.LevelComplete:
                    // Time.timeScale = 0f; // Optional: Pause game logic
                    break;
                case GameState.GameWon:
                    // Time.timeScale = 0f;
                    break;
                case GameState.GameLost:
                    if (TargetSpawner.Instance != null)
                    {
                        TargetSpawner.Instance.StopSpawning();
                    }
                    break;
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
            }
        }
    }
}
