using UnityEngine;

namespace TrustYourEars.Game
{
    [RequireComponent(typeof(Collider))]
    public class TargetScript : MonoBehaviour
    {
        [Header("Target Identity")]
        [SerializeField] private bool isRealTarget = false;
        
        [Header("References")]
        [SerializeField] private GameObject visualMeshParent;
        private Collider targetCollider;
        
        [Header("Hit State")]
        private bool hasBeenHit = false;
        private string assignedIdentifier;

        private void Awake()
        {
            targetCollider = GetComponent<Collider>();
        }

        #region Initialization

        public void Initialize(bool isReal, string identifier, GameObject mesh)
        {
            isRealTarget = isReal;
            assignedIdentifier = identifier;
            
            if (mesh != null)
            {
                // If we already have a visual parent, use it, otherwise set the mesh as child
                if (visualMeshParent != null)
                {
                    mesh.transform.SetParent(visualMeshParent.transform, false);
                }
                else
                {
                    mesh.transform.SetParent(transform, false);
                    visualMeshParent = mesh;
                }
            }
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
            }

            // Despawn after a short delay to allow effects to play
            Invoke(nameof(DespawnTarget), 0.5f);
        }

        private void HandleCorrectHit(Vector3 hitPosition)
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddCorrectHit(hitPosition);
            }
        }

        private void HandleIncorrectHit(Vector3 hitPosition)
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddIncorrectHit(hitPosition);
            }
            TriggerGlitchEffect();
        }

        #endregion

        #region Visual Effects

        private void TriggerGlitchEffect()
        {
            // Visual glitch effect for incorrect hit
            if (visualMeshParent != null)
            {
                Renderer renderer = visualMeshParent.GetComponent<Renderer>();
                if (renderer != null)
                {
                    StartCoroutine(FlickerEffect(renderer));
                }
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
            if (TargetSpawner.Instance != null)
            {
                TargetSpawner.Instance.RemoveTarget(this);
            }

            if (visualMeshParent != null)
            {
                Destroy(visualMeshParent);
            }
            Destroy(gameObject);
        }

        #endregion

        #region Getters

        public bool IsRealTarget => isRealTarget;

        #endregion
    }
}
