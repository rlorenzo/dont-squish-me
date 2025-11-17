using UnityEngine;
using DSM.Core;

namespace DSM.Gameplay
{
    public class DetectionSystem : MonoBehaviour
    {
        [Header("Detection Settings")]
        [SerializeField] private float visualDetectionRange = 10f;
        [SerializeField] private float visualDetectionAngle = 120f;
        [SerializeField] private float audioDetectionRange = 5f;
        [SerializeField] private float flyBuzzRadius = 3f;
        [SerializeField] private LayerMask obstacleMask;

        [Header("State")]
        [SerializeField] private bool isSeen;
        [SerializeField] private bool isHeard;
        [SerializeField] private bool isHidden;

        [Header("References")]
        [SerializeField] private Transform humanHead;
        [SerializeField] private FlyController flyController;

        public bool IsSeen => isSeen;
        public bool IsHeard => isHeard;
        public bool IsHidden => isHidden;
        public bool IsDetected => (isSeen || isHeard) && !isHidden;

        private float checkInterval = 0.1f;
        private float checkTimer;

        private void Start()
        {
            ApplyConfigSettings();

            if (obstacleMask == 0)
            {
                obstacleMask = LayerMask.GetMask("World", "Default");
            }

            if (flyController == null)
            {
                flyController = GetComponent<FlyController>();
            }
        }

        private void ApplyConfigSettings()
        {
            if (MatchManager.Instance?.Config == null) return;

            var config = MatchManager.Instance.Config;
            audioDetectionRange = config.humanHearingRange;
            flyBuzzRadius = config.flyBuzzRadius;
            visualDetectionAngle = config.humanVisionAngle;
            visualDetectionRange = config.humanVisionRange;
        }

        private void Update()
        {
            checkTimer += Time.deltaTime;
            if (checkTimer >= checkInterval)
            {
                checkTimer = 0;
                UpdateDetection();
            }
        }

        private void UpdateDetection()
        {
            if (isHidden)
            {
                isSeen = false;
                isHeard = false;
                return;
            }

            // Find human player
            if (humanHead == null)
            {
                var humanController = FindFirstObjectByType<HumanController>();
                if (humanController != null)
                {
                    humanHead = humanController.transform;
                }
            }

            if (humanHead == null) return;

            CheckVisualDetection();
            CheckAudioDetection();
        }

        private void CheckVisualDetection()
        {
            Vector3 directionToFly = transform.position - humanHead.position;
            float distanceToFly = directionToFly.magnitude;

            // Check if within range
            if (distanceToFly > visualDetectionRange)
            {
                isSeen = false;
                return;
            }

            // Check if within angle
            float angle = Vector3.Angle(humanHead.forward, directionToFly);
            if (angle > visualDetectionAngle / 2f)
            {
                isSeen = false;
                return;
            }

            // Check line of sight (no obstacles)
            if (Physics.Raycast(humanHead.position, directionToFly.normalized, distanceToFly, obstacleMask))
            {
                isSeen = false;
                return;
            }

            isSeen = true;
        }

        private void CheckAudioDetection()
        {
            if (flyController == null)
            {
                isHeard = false;
                return;
            }

            float distanceToHuman = Vector3.Distance(transform.position, humanHead.position);

            // Fly makes more noise when flying/moving fast
            float noiseLevel = 0f;

            if (flyController.IsFlying)
            {
                noiseLevel += 1f;
            }

            if (flyController.CurrentSpeed > 1f)
            {
                noiseLevel += flyController.CurrentSpeed / 5f;
            }

            if (flyController.IsDashing)
            {
                noiseLevel += 2f;
            }

            float effectiveRange = flyBuzzRadius * noiseLevel;
            isHeard = distanceToHuman <= effectiveRange;
        }

        public void SetHidden(bool hidden)
        {
            isHidden = hidden;
            if (hidden)
            {
                isSeen = false;
                isHeard = false;
            }
        }

        public void SetHumanReference(Transform human)
        {
            humanHead = human;
        }

        public float GetDetectionIntensity()
        {
            float intensity = 0f;

            if (isSeen) intensity += 0.6f;
            if (isHeard) intensity += 0.4f;
            if (isHidden) intensity = 0f;

            return Mathf.Clamp01(intensity);
        }

        private void OnDrawGizmosSelected()
        {
            if (humanHead != null)
            {
                // Visual cone
                Gizmos.color = isSeen ? Color.red : Color.yellow;
                Vector3 forward = humanHead.forward * visualDetectionRange;
                Vector3 right = Quaternion.AngleAxis(visualDetectionAngle / 2f, humanHead.up) * forward;
                Vector3 left = Quaternion.AngleAxis(-visualDetectionAngle / 2f, humanHead.up) * forward;

                Gizmos.DrawLine(humanHead.position, humanHead.position + right);
                Gizmos.DrawLine(humanHead.position, humanHead.position + left);

                // Audio range
                Gizmos.color = isHeard ? Color.magenta : Color.cyan;
                Gizmos.DrawWireSphere(humanHead.position, audioDetectionRange);
            }

            // Fly buzz radius
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, flyBuzzRadius);
        }
    }
}
