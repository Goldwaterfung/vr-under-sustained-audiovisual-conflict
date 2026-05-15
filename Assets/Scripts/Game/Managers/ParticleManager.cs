using UnityEngine;

namespace TrustYourEars.Game
{
    public class ParticleManager : MonoBehaviour
    {
        public static ParticleManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        [Header("Particle Systems")]
        [SerializeField] private ParticleSystem hitParticleSystem;
        [SerializeField] private ParticleSystem levelParticleSystem;

        [Header("Positioning")]
        [Tooltip("If true, particles will spawn relative to the Main Camera.")]
        [SerializeField] private bool spawnInFrontOfCamera = true;
        [Tooltip("Distance in front of the camera to spawn.")]
        [SerializeField] private float spawnDistance = 2.0f;
        [Tooltip("Optional: Specific transform to spawn at if not using camera.")]
        [SerializeField] private Transform customSpawnPoint;

        private void Start()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelCompleted.AddListener(OnLevelCompleted);
            }
            else
            {
                Debug.LogWarning("LevelManager Instance is null in ParticleManager");
            }
        }

        private void OnDestroy()
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.OnLevelCompleted.RemoveListener(OnLevelCompleted);
            }
        }

        private void OnLevelCompleted()
        {
            PlayLevelParticles();
        }

        private void PlayLevelParticles()
        {
            if (levelParticleSystem != null)
            {
                var shape = levelParticleSystem.shape;
                shape.shapeType = ParticleSystemShapeType.Cone;

                UpdateLevelParticlePosition();
                levelParticleSystem.Play();
            }
            else
            {
                Debug.LogWarning("Level Particle System is not assigned in ParticleManager");
            }
        }

        private void UpdateLevelParticlePosition()
        {
            Vector3 targetPosition = levelParticleSystem.transform.position;
            Quaternion targetRotation = levelParticleSystem.transform.rotation;

            if (spawnInFrontOfCamera)
            {
                Camera mainCam = Camera.main;
                if (mainCam != null)
                {
                    targetPosition = mainCam.transform.position + (mainCam.transform.forward * spawnDistance);
                    // Optional: Face the camera
                    targetRotation = Quaternion.LookRotation(targetPosition - mainCam.transform.position);
                }
            }
            else if (customSpawnPoint != null)
            {
                targetPosition = customSpawnPoint.position;
                targetRotation = customSpawnPoint.rotation;
            }

            levelParticleSystem.transform.position = targetPosition;
            levelParticleSystem.transform.rotation = targetRotation;
        }

        public float PlayStarParticlesAtPosition(Vector3 position, SkinnedMeshRenderer meshRenderer = null)
        {
            if (hitParticleSystem != null)
            {
                var shape = hitParticleSystem.shape;
                if (meshRenderer != null)
                {
                    shape.shapeType = ParticleSystemShapeType.SkinnedMeshRenderer;
                    shape.skinnedMeshRenderer = meshRenderer;
                    shape.meshShapeType = ParticleSystemMeshShapeType.Triangle;
                }
                else
                {
                    shape.shapeType = ParticleSystemShapeType.Cone;
                }

                hitParticleSystem.transform.position = position;
                hitParticleSystem.Play();
                return hitParticleSystem.main.duration;
            }
            else
            {
                Debug.LogWarning("Star Particle System is not assigned in ParticleManager");
                return 0f;
            }
        }
    }
}
