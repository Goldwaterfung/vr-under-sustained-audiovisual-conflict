using UnityEngine;
using System.Collections.Generic;

namespace TrustYourEars.Game
{
    public class TargetSpawner : MonoBehaviour
    {
        public static TargetSpawner Instance { get; private set; }

        [Header("Spawn Configuration")]
        [SerializeField] private GameObject realTargetPrefab;
        [SerializeField] private List<GameObject> fakeTargetPrefabs;
        [SerializeField] private Transform[] spawnPoints;
        [SerializeField] private float spawnInterval = 2.0f;
        [SerializeField] private int maxActiveTargets = 5;

        [Header("Runtime State")]
        [SerializeField] private List<TargetScript> activeTargets = new List<TargetScript>();
        private float nextSpawnTime = 0f;
        private bool isSpawningActive = false;
        private string currentTargetIdentifier;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Update()
        {
            if (!isSpawningActive) return;

            if (Time.time >= nextSpawnTime && activeTargets.Count < maxActiveTargets)
            {
                SpawnTarget();
                nextSpawnTime = Time.time + spawnInterval;
            }
        }

        public void StartSpawning(string targetIdentifier)
        {
            currentTargetIdentifier = targetIdentifier;
            isSpawningActive = true;
            nextSpawnTime = Time.time; // Spawn immediately
            Debug.Log($"Spawning started. Target: {currentTargetIdentifier}");
        }

        public void StopSpawning()
        {
            isSpawningActive = false;
            CleanupTargets();
        }

        private void SpawnTarget()
        {
            if (realTargetPrefab == null) return;

            Vector3 spawnPosition = GetRandomSpawnPosition();
            
            // Determine if this is a real target or a decoy
            // For now, let's say 50% chance
            bool isReal = Random.value > 0.5f;
            
            GameObject prefabToSpawn = null;
            
            if (isReal)
            {
                prefabToSpawn = realTargetPrefab;
            }
            else
            {
                if (fakeTargetPrefabs != null && fakeTargetPrefabs.Count > 0)
                {
                    int index = Random.Range(0, fakeTargetPrefabs.Count);
                    prefabToSpawn = fakeTargetPrefabs[index];
                }
                else
                {
                    // Fallback if no fake prefabs assigned
                    prefabToSpawn = realTargetPrefab;
                    isReal = true; 
                }
            }

            if (prefabToSpawn == null) return;

            GameObject targetObj = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
            TargetScript targetScript = targetObj.GetComponent<TargetScript>();

            if (targetScript != null)
            {
                // We pass null for visualMesh because the prefab itself is the visual now
                targetScript.Initialize(isReal, currentTargetIdentifier, null);
                activeTargets.Add(targetScript);
                
                if (ScoreManager.Instance != null)
                {
                    ScoreManager.Instance.NotifyTargetSpawned();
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
            foreach (var target in activeTargets)
            {
                if (target != null)
                {
                    Destroy(target.gameObject);
                }
            }
            activeTargets.Clear();
        }
    }
}
