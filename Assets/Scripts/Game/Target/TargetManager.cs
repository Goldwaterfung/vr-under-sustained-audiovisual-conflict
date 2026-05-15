using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Splines;
using TMPro;
using Cysharp.Threading.Tasks;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace TrustYourEars.Game
{
    public class TargetManager : MonoBehaviour
    {
        public static TargetManager Instance { get; private set; }

        public event Action TargetsSpawned;
        public event Action<Transform, Transform> StimulusSpawned;

        public Transform RealTargetTransform => realTargetInstance != null ? realTargetInstance.transform : null;
        public Transform DecoyTargetTransform => decoyTargetInstance != null ? decoyTargetInstance.transform : null;

        [Header("Spawn Configuration")]
        [SerializeField] private List<GameObject> targetPrefabs;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private int maxActiveTargets = 6; // 1 real + 5 fake

        [Header("Incongruent Rules")]
        [SerializeField] private float minTargetDecoySeparationDeg = 60f;
        
        [Header("Goal Configuration")]
        [SerializeField] private SplineContainer splineContainer;

        [Header("Goal Pooling")]
        [SerializeField] private GameObject realGoalPrefab;
        [SerializeField] private GameObject fakeGoalPrefab;
        [SerializeField] private Transform goalsParent;

        [Header("Runtime State")]
        [SerializeField] private List<TargetScript> activeTargets = new List<TargetScript>();

        [Header("Target Text")]
        [SerializeField] private TextMeshPro targetMissionTextAnim;
        public UnityEvent<Animal> OnTargetMissionTextUpdated = new UnityEvent<Animal>();

        [Header("WWise")]
        public AK.Wwise.Event correctHitEvent;
        public AK.Wwise.Event incorrectHitEvent;
        
        // Store spawned targets
        private GameObject realTargetInstance = null;
        private GameObject decoyTargetInstance = null;
        private List<GameObject> fakeTargetInstances = new List<GameObject>();

        // Store spawned goals (pooled)
        private GameObject RealGoal = null;
        private readonly List<GameObject> activeFakeGoalInstances = new List<GameObject>();

        // Reusable lists to avoid GC
        private readonly List<GameObject> _availableFakes = new List<GameObject>();
        private readonly List<GameObject> _prefabsToSpawn = new List<GameObject>();

        private GameObjectPool realGoalPool;
        private GameObjectPool fakeGoalPool;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            realGoalPool = new GameObjectPool(realGoalPrefab, goalsParent);
            fakeGoalPool = new GameObjectPool(fakeGoalPrefab, goalsParent);
        }

        private void Update()
        {
            // Spawning now happens all at once in SpawnAllTargets(), not over time
            // Keep this method for potential future enhancements
        }

        public void StartSpawning()
        {
            CleanupTargets();
            
            // Spawn all targets immediately
            SpawnAllTargets();
        }

        public void StopSpawning()
        {
            CleanupTargets();
        }

        public void RespawnTargets()
        {
            // 1. Get the new condition (already randomized by LevelManager)
            var currentCondition = LevelManager.Instance.GetCurrentLevelData().experimentalCondition;

            CleanupTargets();

            // 2. Switch behavior based on condition
            switch (currentCondition)
            {
                case ExperimentalCondition.Congruent:
                    // Visual: Show 3D Model of Target
                    // Audio: Play Target Sound
                    // Location: SAME direction
                    SpawnCongruent(); 
                    break;

                case ExperimentalCondition.Incongruent:
                    // Visual: Show Decoy (High saliency)
                    // Audio: Play Target Sound
                    // Location: DIFFERENT directions (>= 60 degrees apart)
                    SpawnIncongruent();
                    break;

                case ExperimentalCondition.AudioOnly:
                    // Visual: None (Black screen / Gray background)
                    // Audio: Play Target Sound
                    // Location: Random direction
                    SpawnAudioOnly();
                    break;
            }
        }

        private void SpawnCongruent()
        {
            // For congruent trials, we can use the standard spawning logic
            SpawnAllTargets();
        }

        private void SpawnIncongruent()
        {
            SpawnIncongruentTargets();
        }

        private void SpawnAudioOnly()
        {
            SpawnAudioOnlyTarget();
        }

        private void SpawnIncongruentTargets()
        {
            if (targetPrefabs == null || targetPrefabs.Count == 0)
            {
                Debug.LogError("No target prefabs assigned!");
                return;
            }

            if (spawnPoints == null || spawnPoints.Length < 2)
            {
                Debug.LogWarning("Not enough spawn points for incongruent placement; falling back to default spawning.");
                SpawnAllTargets();
                return;
            }

            Vector3 origin = GetReferenceOrigin();

            int realSpawnIndex = Random.Range(0, spawnPoints.Length);
            int decoySpawnIndex = PickDecoySpawnIndex(origin, realSpawnIndex);

            // In incongruent trials, the real target's visible mesh is the visual decoy.
            // The sound source remains the real target's offset sound emitter.
            int realPrefabIndex = Random.Range(0, targetPrefabs.Count);
            GameObject realPrefab = targetPrefabs[realPrefabIndex];

            _availableFakes.Clear();
            for (int i = 0; i < targetPrefabs.Count; i++)
            {
                if (i != realPrefabIndex) _availableFakes.Add(targetPrefabs[i]);
            }
            // Shuffle fakes
            for (int i = 0; i < _availableFakes.Count; i++)
            {
                int swap = Random.Range(i, _availableFakes.Count);
                (_availableFakes[i], _availableFakes[swap]) = (_availableFakes[swap], _availableFakes[i]);
            }

            // Spawn the real target. Its visual position serves as the decoy reference.
            Vector3 realPos = spawnPoints[realSpawnIndex].position;
            realTargetInstance = Instantiate(realPrefab, realPos, Quaternion.identity);
            decoyTargetInstance = realTargetInstance;

            NavLoop realNav = realTargetInstance.GetComponent<NavLoop>();
            if (realNav != null) LevelManager.Instance.SetTargetIdentifer(realNav.animalType);

            TargetScript realTargetScript = realTargetInstance.GetComponent<TargetScript>();
            if (realTargetScript != null)
            {
                realTargetScript.Initialize(true);
                activeTargets.Add(realTargetScript);
            }

            // Spawn fake distractors at other positions (best-effort unique indices).
            int desiredFakeCount = Mathf.Max(0, maxActiveTargets - 1);
            int remainingFakeToSpawn = Mathf.Min(_availableFakes.Count, desiredFakeCount);

            var used = new HashSet<int> { realSpawnIndex };
            for (int i = 0; i < remainingFakeToSpawn; i++)
            {
                int spawnIndex = PickUnusedSpawnIndex(used);
                Vector3 pos = spawnPoints[spawnIndex].position;
                used.Add(spawnIndex);

                GameObject fakeObj = Instantiate(_availableFakes[i], pos, Quaternion.identity);
                fakeTargetInstances.Add(fakeObj);

                TargetScript fakeScript = fakeObj.GetComponent<TargetScript>();
                if (fakeScript != null)
                {
                    fakeScript.Initialize(false);
                    activeTargets.Add(fakeScript);
                }
            }

            AssignGoalsToTargets();
            UpdateTargetMissionText(LevelManager.Instance.GetCurrentLevelData().currentTargetIdentifier);

            PublishStimulusPlacement();
        }

        private void SpawnAudioOnlyTarget()
        {
            if (targetPrefabs == null || targetPrefabs.Count == 0)
            {
                Debug.LogError("No target prefabs assigned!");
                return;
            }

            // Spawn only the real target, hide its renderers (audio-only).
            int realPrefabIndex = Random.Range(0, targetPrefabs.Count);
            GameObject realPrefab = targetPrefabs[realPrefabIndex];

            Vector3 pos = GetRandomSpawnPosition();
            realTargetInstance = Instantiate(realPrefab, pos, Quaternion.identity);
            decoyTargetInstance = null;
            fakeTargetInstances.Clear();

            NavLoop navLoop = realTargetInstance.GetComponent<NavLoop>();
            if (navLoop != null) LevelManager.Instance.SetTargetIdentifer(navLoop.animalType);

            TargetScript script = realTargetInstance.GetComponent<TargetScript>();
            if (script != null)
            {
                script.Initialize(true);
                activeTargets.Add(script);
            }

            SetRenderersEnabled(realTargetInstance, false);

            AssignGoalsToTargets();
            UpdateTargetMissionText(LevelManager.Instance.GetCurrentLevelData().currentTargetIdentifier);

            PublishStimulusPlacement();
        }

        private Vector3 GetReferenceOrigin()
        {
            Camera cam = Camera.main;
            return cam != null ? cam.transform.position : Vector3.zero;
        }

        private int PickDecoySpawnIndex(Vector3 origin, int realSpawnIndex)
        {
            float bestSep = -1f;
            int bestIndex = -1;

            Vector3 realPos = spawnPoints[realSpawnIndex].position;
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (i == realSpawnIndex) continue;

                float sep = HorizontalSeparationDeg(origin, realPos, spawnPoints[i].position);
                if (sep >= minTargetDecoySeparationDeg)
                {
                    // Prefer the first valid randomly-ish by tracking best separation,
                    // but keep it deterministic enough without extra allocations.
                    if (sep > bestSep)
                    {
                        bestSep = sep;
                        bestIndex = i;
                    }
                }
            }

            if (bestIndex >= 0) return bestIndex;

            // Fallback: any other point
            int fallback = realSpawnIndex;
            while (fallback == realSpawnIndex)
            {
                fallback = Random.Range(0, spawnPoints.Length);
            }
            return fallback;
        }

        private int PickUnusedSpawnIndex(HashSet<int> used)
        {
            if (spawnPoints == null || spawnPoints.Length == 0) return 0;

            for (int tries = 0; tries < 16; tries++)
            {
                int idx = Random.Range(0, spawnPoints.Length);
                if (!used.Contains(idx)) return idx;
            }

            // Fallback: first available
            for (int i = 0; i < spawnPoints.Length; i++)
            {
                if (!used.Contains(i)) return i;
            }
            return 0;
        }

        private static float HorizontalSeparationDeg(Vector3 origin, Vector3 aWorld, Vector3 bWorld)
        {
            Vector3 a = aWorld - origin;
            Vector3 b = bWorld - origin;
            a.y = 0f;
            b.y = 0f;
            if (a == Vector3.zero || b == Vector3.zero) return 0f;
            return Vector3.Angle(a.normalized, b.normalized);
        }

        private static void SetRenderersEnabled(GameObject root, bool enabled)
        {
            if (root == null) return;
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = enabled;
            }
        }

        private void PublishStimulusPlacement()
        {
            StimulusSpawned?.Invoke(RealTargetTransform, DecoyTargetTransform);
            TargetsSpawned?.Invoke();
        }

        private void SpawnAllTargets()
        {
            if (targetPrefabs == null || targetPrefabs.Count == 0)
            {
                Debug.LogError("No target prefabs assigned!");
                return;
            }

            decoyTargetInstance = null;

            // Randomly select one to be real
            int realTargetIndex = Random.Range(0, targetPrefabs.Count);
            GameObject selectedRealPrefab = targetPrefabs[realTargetIndex];

            // The rest are fakes
            _availableFakes.Clear();
            for (int i = 0; i < targetPrefabs.Count; i++)
            {
                if (i != realTargetIndex)
                {
                    _availableFakes.Add(targetPrefabs[i]);
                }
            }

            // Step 1 & 2: Randomly select which prefabs to use
            _prefabsToSpawn.Clear();
            
            // Add 1 real target
            _prefabsToSpawn.Add(selectedRealPrefab);
            
            // Randomly pick fake targets
            // Shuffle the list (Fisher-Yates shuffle)
            for (int i = 0; i < _availableFakes.Count; i++)
            {
                GameObject temp = _availableFakes[i];
                int randomIndex = Random.Range(i, _availableFakes.Count);
                _availableFakes[i] = _availableFakes[randomIndex];
                _availableFakes[randomIndex] = temp;
            }

            // Add all available fake targets (up to 5 maximum)
            int desiredFakeCount = Mathf.Max(0, maxActiveTargets - 1);
            int fakeTargetCount = Mathf.Min(_availableFakes.Count, desiredFakeCount);
            for (int i = 0; i < fakeTargetCount; i++)
            {
                _prefabsToSpawn.Add(_availableFakes[i]);
            }
            
            // Step 3: Instantiate all targets
            for (int i = 0; i < _prefabsToSpawn.Count; i++)
            {
                Vector3 spawnPosition = GetRandomSpawnPosition();
                GameObject targetObj = Instantiate(_prefabsToSpawn[i], spawnPosition, Quaternion.identity);
                
                bool isReal = (i == 0); // First in list is real target
                
                if (isReal)
                {
                    realTargetInstance = targetObj;
                    NavLoop navLoop = targetObj.GetComponent<NavLoop>();
                    if (navLoop != null) LevelManager.Instance.SetTargetIdentifer(navLoop.animalType);
                }
                else
                {
                    fakeTargetInstances.Add(targetObj);
                }

                TargetScript targetScript = targetObj.GetComponent<TargetScript>();
                if (targetScript != null)
                {
                    targetScript.Initialize(isReal);
                    activeTargets.Add(targetScript);
                }
            }

            // Step 4 & 5: Find goals and assign to NavLoop
            AssignGoalsToTargets();

            UpdateTargetMissionText(LevelManager.Instance.GetCurrentLevelData().currentTargetIdentifier);

            PublishStimulusPlacement();
        }

        private void AssignGoalsToTargets()
        {
            // Goals are now spawned via pooling (tags "RealGoal" / "FakeGoal"), not scene-tag lookups.
            ReleaseAllGoals();

            if (realTargetInstance != null)
            {
                if (realGoalPrefab == null)
                {
                    Debug.LogError("Real goal prefab is not assigned (expected tag: 'RealGoal').");
                }
                else
                {
                    RealGoal = realGoalPool.Get();
                    RealGoal.GetComponent<GoalMovement>().SetSplineContainer(splineContainer);
                    NavLoop navLoop = realTargetInstance.GetComponent<NavLoop>();
                    if (navLoop != null)
                    {
                        navLoop.goal = RealGoal.transform;
                        Debug.Log("Assigned pooled RealGoal to real target");
                    }
                    else
                    {
                        Debug.LogWarning("Real target does not have NavLoop component!");
                    }
                }
            }

            if (fakeTargetInstances.Count > 0)
            {
                if (fakeGoalPrefab == null)
                {
                    Debug.LogError("Fake goal prefab is not assigned (expected tag: 'FakeGoal').");
                }
                else
                {
                    // Ensure enough pooled fake goals for current target count
                    int neededFakeGoals = fakeTargetInstances.Count;
                    for (int i = 0; i < neededFakeGoals; i++)
                    {
                        GameObject fakeGoal = fakeGoalPool.Get();
                        fakeGoal.GetComponent<GoalMovement>().SetSplineContainer(splineContainer);
                        activeFakeGoalInstances.Add(fakeGoal);

                        GameObject targetObj = fakeTargetInstances[i];
                        if (targetObj == null) continue;

                        NavLoop navLoop = targetObj.GetComponent<NavLoop>();
                        if (navLoop != null)
                        {
                            navLoop.goal = fakeGoal.transform;
                            Debug.Log($"Assigned pooled FakeGoal to fake target {i + 1}");
                        }
                        else
                        {
                            Debug.LogWarning($"Fake target {i + 1} does not have NavLoop component!");
                        }
                    }
                }
            }
        }

        private Vector3 GetRandomSpawnPosition()
        {
            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
                return point.position;
            }

            return transform.position;
        }

        public void RemoveTarget(TargetScript target)
        {
            if (activeTargets.Contains(target))
            {
                activeTargets.Remove(target);
            }
        }

        private void CleanupTargets()
        {
            ReleaseAllGoals();
            foreach (var target in activeTargets)
            {
                if (target != null)
                {
                    Destroy(target.gameObject);
                }
            }
            activeTargets.Clear();

            realTargetInstance = null;
            decoyTargetInstance = null;
            fakeTargetInstances.Clear();
        }

        private void ReleaseAllGoals()
        {
            if (RealGoal != null)
            {
                realGoalPool.Release(RealGoal);
                RealGoal = null;
            }

            for (int i = 0; i < activeFakeGoalInstances.Count; i++)
            {
                if (activeFakeGoalInstances[i] != null)
                {
                    fakeGoalPool.Release(activeFakeGoalInstances[i]);
                }
            }
            activeFakeGoalInstances.Clear();
        }

        public async void UpdateTargetMissionText(Animal targetIdentifier)
        {
            if (targetMissionTextAnim != null)
            {
                targetMissionTextAnim.text = $"Find {targetIdentifier}!";
                targetMissionTextAnim.gameObject.SetActive(true);

                Vector3 startPosition = targetMissionTextAnim.transform.localPosition;
                Vector3 endPosition = startPosition + new Vector3(0, 0.25f, 0);

                float duration = 2f;
                float elapsed = 0f;

                while (elapsed < duration)
                {
                    if (targetMissionTextAnim == null) return;

                    elapsed += Time.deltaTime;
                    targetMissionTextAnim.transform.localPosition = Vector3.Lerp(startPosition, endPosition, elapsed / duration);
                    await UniTask.Yield();
                }

                if (targetMissionTextAnim != null)
                {
                    targetMissionTextAnim.gameObject.SetActive(false);
                    targetMissionTextAnim.transform.localPosition = startPosition;
                }

                OnTargetMissionTextUpdated?.Invoke(targetIdentifier);
            }
        }

        private sealed class GameObjectPool
        {
            private readonly GameObject prefab;
            private readonly Transform parent;
            private readonly Stack<GameObject> pool = new Stack<GameObject>();

            public GameObjectPool(GameObject prefab, Transform parent)
            {
                this.prefab = prefab;
                this.parent = parent;
            }

            public GameObject Get()
            {
                if (prefab == null)
                {
                    return null;
                }

                while (pool.Count > 0)
                {
                    GameObject instance = pool.Pop();
                    if (instance == null) continue;
                    instance.SetActive(true);
                    return instance;
                }

                return Instantiate(prefab, parent);
            }

            public void Release(GameObject instance)
            {
                if (instance == null) return;
                instance.SetActive(false);
                if (parent != null)
                {
                    instance.transform.SetParent(parent, false);
                }
                pool.Push(instance);
            }
        }
    }
}
