using System;
using UnityEngine;

namespace TrustYourEars.Game
{
    public class TargetScript : MonoBehaviour
    {
        public static event Action<TargetScript> RealTargetHit;
        [Header("Target Identity")]
        [SerializeField] private bool isRealTarget = false;
        
        [Header("References")]
        [SerializeField] private GameObject visualMesh;
        [SerializeField] private GameObject soundObject;
        
        [Header("Hit State")]
        private bool hasBeenHit = false;

        #region Initialization

        public void Initialize(bool isReal)
        {
            isRealTarget = isReal;
        }

        #endregion

        #region Hit Detection

        public void OnRaycastHit(RaycastHit hit)
        {
            if (hasBeenHit) return;
            hasBeenHit = true;

            if (isRealTarget)
            {
                HandleCorrectHit(hit.point);
            }
            else
            {
                HandleIncorrectHit(hit.point);
                // Despawn after a short delay to allow effects to play
                Invoke(nameof(DespawnTarget), 0.5f);
            }
        }

        private void HandleCorrectHit(Vector3 hitPosition)
        {
            RealTargetHit?.Invoke(this);
            TargetManager.Instance.correctHitEvent.Post(soundObject);

            float particleDuration = 0f;
            if (ParticleManager.Instance != null)
            {
                SkinnedMeshRenderer meshRenderer = (transform.childCount > 0) ? transform.GetChild(1).GetComponent<SkinnedMeshRenderer>() : null;
                particleDuration = ParticleManager.Instance.PlayStarParticlesAtPosition(transform.position, meshRenderer);
            }
            
            StartCoroutine(RespawnSequence(particleDuration));
        }

        private System.Collections.IEnumerator RespawnSequence(float delay)
        {
            // 1. Wait for particles/feedback to finish
            yield return new WaitForSeconds(delay);

            // 2. Advance condition for the NEXT trial (scheduled by LevelManager), update visual accordingly
            bool hasNextTrial = true;
            if (LevelManager.Instance != null)
            {
                hasNextTrial = LevelManager.Instance.AdvanceToNextTrialCondition();
            }

            // 3. Trigger the Spawner (which will read the new condition we just set)
            if (hasNextTrial && TargetManager.Instance != null)
            {
                Debug.Log("Real target hit, triggering respawn sequence.");
                TargetManager.Instance.RespawnTargets();
            }

            // 4. Destroy this old target
            DespawnTarget();

            // 5. Activate the next target identifier text for user guidance
            if (LevelManager.Instance != null)
            {

            }
        }

        private void HandleIncorrectHit(Vector3 hitPosition)
        {
            Debug.Log("Incorrect target hit.");
            TargetManager.Instance.incorrectHitEvent.Post(soundObject);
            TriggerGlitchEffect();
        }

        #endregion

        #region Visual Effects

        private void TriggerGlitchEffect()
        {
            // Visual glitch effect for incorrect hit
            if (visualMesh == null) return;

            Renderer renderer = visualMesh.GetComponent<Renderer>();
            if (renderer != null)
            {
                StartCoroutine(FlickerEffect(renderer));
            }
        }

        private System.Collections.IEnumerator FlickerEffect(Renderer renderer)
        {
            for (int i = 0; i < 3; i++)
            {
                renderer.enabled = false;
                yield return new WaitForSeconds(0.05f);
                renderer.enabled = true;
                yield return new WaitForSeconds(0.05f);
            }
        }

        #endregion

        #region Cleanup

        private void DespawnTarget()
        {
            if (TargetManager.Instance != null)
            {
                TargetManager.Instance.RemoveTarget(this);
            }

            if (visualMesh != null)
            {
                Destroy(visualMesh);
            }
            Destroy(gameObject);
        }

        #endregion

        #region Getters

        public bool IsRealTarget => isRealTarget;

        #endregion
    }
}
