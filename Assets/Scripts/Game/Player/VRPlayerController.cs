using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TrustYourEars.Game
{
    public class VRPlayerController : MonoBehaviour
    {
        public enum FireOutcome
        {
            Miss,
            HitRealTarget,
            HitFakeTarget,
            HitUnknown
        }

        [Serializable]
        public readonly struct FireAttempt
        {
            public readonly DateTime TimestampUtc;
            public readonly Transform Controller;
            public readonly bool RayHit;
            public readonly FireOutcome Outcome;
            public readonly Vector3 HitPoint;

            public FireAttempt(DateTime timestampUtc, Transform controller, bool rayHit, FireOutcome outcome, Vector3 hitPoint)
            {
                TimestampUtc = timestampUtc;
                Controller = controller;
                RayHit = rayHit;
                Outcome = outcome;
                HitPoint = hitPoint;
            }
        }

        public event Action<Transform> ConfirmPerformed;
        public event Action<FireAttempt> FireAttempted;

        public Transform ActiveController => activeController;

        [Header("Raycast Settings")]
        [SerializeField] private float rayMaxDistance = 50f;
        [SerializeField] private LayerMask aimTargetLayer;
        [SerializeField] private LayerMask fireTargetLayer;
        [SerializeField] private GameObject rayBeamCylinder;
        [SerializeField] private float rayBeamRadius = 0.02f;
        [SerializeField] private float spotAngle = 30f;
        [SerializeField] private Material glowMaterial;

        [Header("Visual Feedback")]
        private bool isAimRayActive = false; // Changed from SerializeField to prevent Inspector override
        [SerializeField] private Color rayColorIdle = Color.cyan;
        [SerializeField] private Color rayColorHit = Color.green;
        [SerializeField] private Color rayColorMiss = Color.red;

        [Header("WWise")]
        [SerializeField] private AK.Wwise.Event shootEvent;
        [SerializeField] private AK.Wwise.Event lightOnEvent;
        [SerializeField] private AK.Wwise.Event lightOffEvent;

        [Header("Controller")]
        [SerializeField] private Transform activeController;

        #region Input
        private void OnAimInput(bool isAiming)
        {
            if (isAiming)
            {
                isAimRayActive = true;
                AimRaycast();
                lightOnEvent.Post(gameObject);
            }
            else
            {
                isAimRayActive = false;
                lightOffEvent.Post(gameObject);
            }
        }

        public void OnFireInput(bool isFiring)
        {
            if (isFiring)
            {
                shootEvent.Post(gameObject);
                FireRaycast();
            }
        }

        public void OnFire(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                ConfirmPerformed?.Invoke(activeController);
                OnFireInput(true);
                Debug.Log($"OnFire Performed - isFiring: true");
            }
        }
    
        public void OnAim(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                // Toggle the aim state
                isAimRayActive = !isAimRayActive;
                OnAimInput(isAimRayActive);
                Debug.Log($"OnAim toggled - isAimRayActive is now: {isAimRayActive}");
            }
        }

        #endregion

        private void Start()
        {
            // Setup ray beam cylinder
            if (rayBeamCylinder == null)
            {
                rayBeamCylinder = new GameObject("RayBeam");
                rayBeamCylinder.transform.SetParent(activeController);
                
                MeshFilter meshFilter = rayBeamCylinder.AddComponent<MeshFilter>();
                meshFilter.mesh = GenerateConeMesh();
                
                rayBeamCylinder.AddComponent<MeshRenderer>();
                
                rayBeamCylinder.SetActive(false);
            }

            ConfigureRayBeam();
        }

        private Mesh GenerateConeMesh()
        {
            Mesh mesh = new Mesh();
            mesh.name = "Cone";

            int segments = 32;
            float radius = 1f;
            float length = 1f;

            // Vertices: Tip ring + Base ring
            // We use a "tip ring" (all at 0,0,0) to allow unique normals/UVs per segment if needed,
            // and specifically to match the vertex count of the base ring for easy triangle logic.
            // We need segments + 1 vertices for the rings to handle UV wrapping (0 to 1).
            
            int ringVertexCount = segments + 1;
            Vector3[] vertices = new Vector3[ringVertexCount * 2];
            Vector3[] normals = new Vector3[vertices.Length];
            Vector2[] uvs = new Vector2[vertices.Length];
            int[] triangles = new int[segments * 3]; // 3 for side only

            // Calculate slope for normals
            // Cone slope: rise = radius, run = length. 
            // Normal is perpendicular to surface.
            float slope = radius / length;
            float slopeCos = 1f / Mathf.Sqrt(1 + slope * slope);
            float slopeSin = slope * slopeCos;

            for (int i = 0; i < ringVertexCount; i++)
            {
                float ratio = (float)i / segments;
                float angle = ratio * Mathf.PI * 2f;
                float cos = Mathf.Cos(angle);
                float sin = Mathf.Sin(angle);

                // Normal vector (pointing out)
                // For a cone along Z, normal has XY component and Z component.
                // Z component depends on cone opening angle.
                Vector3 normal = new Vector3(cos * slopeCos, sin * slopeCos, -slopeSin); // Approximate normal for side

                // Tip Vertex (Index i)
                vertices[i] = Vector3.zero;
                uvs[i] = new Vector2(ratio, 0f);
                normals[i] = normal;

                // Base Vertex (Index ringVertexCount + i)
                vertices[ringVertexCount + i] = new Vector3(cos * radius, sin * radius, length);
                uvs[ringVertexCount + i] = new Vector2(ratio, 1f);
                normals[ringVertexCount + i] = normal;
            }

            int triIndex = 0;
            for (int i = 0; i < segments; i++)
            {
                // Side Triangles (Tip[i], Base[i+1], Base[i])
                // Winding order: Clockwise for front face?
                // Let's assume standard Unity winding (CW).
                // 0 (Tip) -> Right -> Left?
                // If we look from outside, Tip is top.
                // Base[i] is left, Base[i+1] is right.
                // Tip -> Base[i+1] -> Base[i]
                
                triangles[triIndex++] = i; // Tip
                triangles[triIndex++] = ringVertexCount + i + 1; // Base Next
                triangles[triIndex++] = ringVertexCount + i; // Base Current
            }

            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = triangles;
            
            return mesh;
        }

        private void FixedUpdate()
        {
            // Update visual ray
            UpdateRayVisual();
        }

        #region Raycasting

        private void FireRaycast()
        {
            // Sync transforms to ensure NavMeshAgent movement is reflected in physics
            Physics.SyncTransforms();

            Ray ray = new Ray(activeController.position, activeController.forward);
            
            // Use SphereCast for more forgiving hit detection
            if (Physics.SphereCast(ray, rayBeamRadius, out RaycastHit hit, rayMaxDistance, fireTargetLayer))
            {
                TargetScript target = hit.collider.GetComponentInParent<TargetScript>();
                if (target != null)
                {
                    if (target.IsRealTarget)
                    {
                        FireAttempted?.Invoke(new FireAttempt(DateTime.UtcNow, activeController, true, FireOutcome.HitRealTarget, hit.point));
                        FlashRayColor(rayColorHit);
                        target.OnRaycastHit(hit);
                        TriggerHapticFeedback();
                        Debug.Log($"Hit real target!");
                    }
                    else
                    {
                        FireAttempted?.Invoke(new FireAttempt(DateTime.UtcNow, activeController, true, FireOutcome.HitFakeTarget, hit.point));
                        FlashRayColor(rayColorMiss);
                        target.OnRaycastHit(hit);
                        Debug.Log($"Hit fake target!");
                    }
                }
                else
                {
                    FireAttempted?.Invoke(new FireAttempt(DateTime.UtcNow, activeController, true, FireOutcome.HitUnknown, hit.point));
                }
            }
            else
            {
                FireAttempted?.Invoke(new FireAttempt(DateTime.UtcNow, activeController, false, FireOutcome.Miss, Vector3.zero));
                Debug.Log("Missed!");
            }
        }

        private void AimRaycast()
        {
            Physics.SyncTransforms();
            Ray ray = new Ray(activeController.position, activeController.forward);
            
            if (Physics.SphereCast(ray, rayBeamRadius, out RaycastHit hit, rayMaxDistance, aimTargetLayer))
            {
                FlashRayColor(rayColorHit);
            }
        }

        #endregion

        #region Visual Feedback

        private void ConfigureRayBeam()
        {
            if (rayBeamCylinder == null) return;

            MeshRenderer renderer = rayBeamCylinder.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                // Use provided glow material or create a default one
                if (glowMaterial != null)
                {
                    renderer.material = glowMaterial;
                }
                
                renderer.material.color = rayColorIdle;
            }
        }

        private void UpdateRayVisual()
        {
            if (!isAimRayActive)
            {
                rayBeamCylinder.SetActive(false);
                return;
            }

            rayBeamCylinder.SetActive(true);

            // Set ray start and end positions
            Vector3 startPos = activeController.position;
            float beamLength = rayMaxDistance;

            // Check if ray hits something
            Ray ray = new Ray(startPos, activeController.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, rayMaxDistance))
            {
                beamLength = hit.distance;
            }

            // Position cone at start
            rayBeamCylinder.transform.position = startPos;
            
            // Rotate cone to align with forward direction (cone is Z-axis)
            rayBeamCylinder.transform.rotation = activeController.rotation;
            
            // Scale cone: Z for length, X and Y for radius based on angle
            float radius = beamLength * Mathf.Tan(spotAngle * 0.5f * Mathf.Deg2Rad);
            rayBeamCylinder.transform.localScale = new Vector3(radius, radius, beamLength);
        }

        private void FlashRayColor(Color color)
        {
            if (rayBeamCylinder == null || !isAimRayActive) return;

            MeshRenderer renderer = rayBeamCylinder.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.material.color = color;
                renderer.material.SetColor("_EmissionColor", color * 2f);
            }
            Invoke(nameof(ResetRayColor), 0.2f);
        }

        private void ResetRayColor()
        {
            if (rayBeamCylinder == null || !isAimRayActive) return;

            MeshRenderer renderer = rayBeamCylinder.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.material.color = rayColorIdle;
                renderer.material.SetColor("_EmissionColor", rayColorIdle * 2f);
            }
        }

        #endregion

        #region Haptic Feedback

        private void TriggerHapticFeedback()
        {
            // TODO: Implement haptic feedback using XR controller vibration
            // This requires proper XR integration
            Debug.Log("Haptic feedback triggered");
        }

        #endregion

        #region Gizmos

        private void OnDrawGizmos()
        {
            if (activeController != null)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawRay(activeController.position, activeController.forward * rayMaxDistance);
            }
        }

        #endregion
    }
}
