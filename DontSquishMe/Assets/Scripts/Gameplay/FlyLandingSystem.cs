using UnityEngine;
using DSM.Core;

namespace DSM.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    public class FlyLandingSystem : MonoBehaviour
    {
        [Header("Landing Settings")]
        [SerializeField] private float landingCheckDistance = 0.1f;
        [SerializeField] private float surfaceAlignSpeed = 10f;
        [SerializeField] private LayerMask landableSurfaces;
        [SerializeField] private float wallClimbSpeed = 1f;

        [Header("Audio")]
        [SerializeField] private AudioSource landingSoundSource;

        private Rigidbody rb;
        private FlyFlightSystem flightSystem;
        private bool isLanded;
        private Vector3 landedSurfaceNormal = Vector3.up;
        private Vector3 landedPosition;

        public bool IsLanded => isLanded;
        public Vector3 SurfaceNormal => landedSurfaceNormal;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            flightSystem = GetComponent<FlyFlightSystem>();

            if (landableSurfaces == 0)
            {
                landableSurfaces = LayerMask.GetMask("World", "Default");
            }
        }

        public bool CanLand()
        {
            // Check for nearby surface in multiple directions
            Vector3[] checkDirections = new Vector3[]
            {
                -transform.up,      // Below
                transform.forward,  // Front
                -transform.forward, // Back
                transform.right,    // Right
                -transform.right,   // Left
                transform.up        // Above (ceiling)
            };

            foreach (var direction in checkDirections)
            {
                if (Physics.Raycast(transform.position, direction, out RaycastHit hit, landingCheckDistance, landableSurfaces))
                {
                    landedSurfaceNormal = hit.normal;
                    landedPosition = hit.point;
                    return true;
                }
            }

            return false;
        }

        public void Land()
        {
            if (!CanLand()) return;

            isLanded = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // Align to surface
            AlignToSurface(landedSurfaceNormal);

            // Position on surface
            transform.position = landedPosition + landedSurfaceNormal * 0.05f;

            if (flightSystem != null)
            {
                flightSystem.OnLanded();
            }

            if (landingSoundSource != null)
            {
                landingSoundSource.Play();
            }

            Debug.Log($"[FlyLandingSystem] Landed on surface with normal: {landedSurfaceNormal}");
        }

        public void TakeOff()
        {
            isLanded = false;
            landedSurfaceNormal = Vector3.up;

            // Push off from surface
            rb.AddForce(transform.up * 2f, ForceMode.Impulse);

            // Reset rotation to upright
            StartCoroutine(ResetRotationCoroutine());

            Debug.Log("[FlyLandingSystem] Taking off");
        }

        private System.Collections.IEnumerator ResetRotationCoroutine()
        {
            float elapsed = 0f;
            float duration = 0.3f;
            Quaternion startRotation = transform.rotation;
            Vector3 targetForward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            if (targetForward.magnitude < 0.1f)
            {
                targetForward = Vector3.forward;
            }
            Quaternion targetRotation = Quaternion.LookRotation(targetForward, Vector3.up);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                transform.rotation = Quaternion.Slerp(startRotation, targetRotation, elapsed / duration);
                yield return null;
            }
        }

        public void HandleLandedMovement(Vector2 moveInput)
        {
            if (!isLanded) return;

            // Project movement onto landing surface
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, landedSurfaceNormal).normalized;
            Vector3 right = Vector3.ProjectOnPlane(transform.right, landedSurfaceNormal).normalized;

            Vector3 movement = (forward * moveInput.y + right * moveInput.x) * wallClimbSpeed;
            rb.MovePosition(rb.position + movement * Time.fixedDeltaTime);

            // Check if still on surface
            if (!Physics.Raycast(transform.position, -landedSurfaceNormal, landingCheckDistance * 2f, landableSurfaces))
            {
                // Lost contact with surface
                TakeOff();
            }

            // Regenerate stamina while landed
            if (flightSystem != null)
            {
                flightSystem.RestoreStamina(MatchManager.Instance?.Config?.flyStaminaRegenRate ?? 15f * Time.fixedDeltaTime);
            }
        }

        private void AlignToSurface(Vector3 normal)
        {
            Quaternion targetRotation = Quaternion.FromToRotation(transform.up, normal) * transform.rotation;
            transform.rotation = targetRotation;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawRay(transform.position, -transform.up * landingCheckDistance);
            Gizmos.DrawRay(transform.position, transform.forward * landingCheckDistance);
            Gizmos.DrawRay(transform.position, -transform.forward * landingCheckDistance);
            Gizmos.DrawRay(transform.position, transform.right * landingCheckDistance);
            Gizmos.DrawRay(transform.position, -transform.right * landingCheckDistance);
            Gizmos.DrawRay(transform.position, transform.up * landingCheckDistance);

            if (isLanded)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawRay(transform.position, landedSurfaceNormal * 0.2f);
            }
        }
    }
}
