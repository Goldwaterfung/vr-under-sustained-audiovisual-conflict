using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TrustYourEars.Game
{
    public enum GameState
    {
        Playing,
        LevelComplete,
        GameWon,
        GameLost,
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public GameState CurrentState { get; private set; }

        [Header("Lighting Settings")]
        [SerializeField] private Light directionalLight;
        private Coroutine _directionalLightCoroutine;
        private Coroutine _environmentLightCoroutine;

        [Header("WWise")]
        [SerializeField] private AK.Wwise.Event gameWonEvent;
        [SerializeField] private AK.Wwise.Event gameOverEvent;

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

        public bool StartGame()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.StartFirstLevel();
            }
            SetState(GameState.Playing);
            return true;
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
            Debug.LogWarning("Loading next level...");
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.LoadNextLevel();
            }
            SetState(GameState.Playing);
        }

        public void GameOver()
        {
            SetState(GameState.GameLost);
            PostGameOverSound();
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
                    if (TargetManager.Instance != null)
                    {
                        TargetManager.Instance.StopSpawning();
                    }
                    break;
                case GameState.Playing:
                    Time.timeScale = 1f;
                    break;
            }
        }

        public void PostGameWonSound()
        {
            gameWonEvent.Post(gameObject);
        }

        public void PostGameOverSound()
        {
            gameOverEvent.Post(gameObject);
        }

        public void SetEnvironmentLightingIntensity(float targetIntensity, float duration = 1.5f)
        {
            if (_environmentLightCoroutine != null)
            {
                StopCoroutine(_environmentLightCoroutine);
            }
            _environmentLightCoroutine = StartCoroutine(LerpAmbientIntensity(targetIntensity, duration));
        }

        private System.Collections.IEnumerator LerpAmbientIntensity(float targetIntensity, float duration)
        {
            float startIntensity = RenderSettings.ambientIntensity;
            float time = 0f;

            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                RenderSettings.ambientIntensity = Mathf.Lerp(startIntensity, targetIntensity, t);
                yield return null;
            }

            RenderSettings.ambientIntensity = targetIntensity;
        }

        public void SetDirectionalLightIntensity(float targetIntensity, float duration = 1.5f)
        {
            if (directionalLight == null) return;

            if (_directionalLightCoroutine != null)
            {
                StopCoroutine(_directionalLightCoroutine);
            }
            _directionalLightCoroutine = StartCoroutine(LerpDirectionalLightIntensity(targetIntensity, duration));
        }

        private System.Collections.IEnumerator LerpDirectionalLightIntensity(float targetIntensity, float duration)
        {
            float startIntensity = directionalLight.intensity;
            float time = 0f;

            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                directionalLight.intensity = Mathf.Lerp(startIntensity, targetIntensity, t);
                yield return null;
            }

            directionalLight.intensity = targetIntensity;
        }
    }
}
