using UnityEngine;

namespace DSM.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class HidingSpot : MonoBehaviour
    {
        [SerializeField] private bool isNestLocation;
        [SerializeField] private Transform spawnPoint;

        private bool flyInside;

        public bool IsFlyInside => flyInside;
        public bool IsNestLocation => isNestLocation;
        public Transform SpawnPoint => spawnPoint != null ? spawnPoint : transform;

        private void Start()
        {
            gameObject.layer = LayerMask.NameToLayer("Triggers");
            gameObject.tag = "HidingSpot";

            var collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Fly"))
            {
                flyInside = true;
                Debug.Log($"[HidingSpot] Fly entered hiding spot: {gameObject.name}");

                var detectionSystem = other.GetComponent<DetectionSystem>();
                if (detectionSystem != null)
                {
                    detectionSystem.SetHidden(true);
                }

                // Check for win condition if this is a nest and fly has enough crumbs
                if (isNestLocation && Core.MatchManager.Instance != null)
                {
                    int collectedCrumbs = Core.MatchManager.Instance.CollectedCrumbs;
                    int requiredCrumbs = Core.MatchManager.Instance.Config.crumbsToWin;

                    if (collectedCrumbs >= requiredCrumbs)
                    {
                        Core.MatchManager.Instance.EndRound(Core.WinCondition.FlyCrumbCollection);
                    }
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Fly"))
            {
                flyInside = false;
                Debug.Log($"[HidingSpot] Fly left hiding spot: {gameObject.name}");

                var detectionSystem = other.GetComponent<DetectionSystem>();
                if (detectionSystem != null)
                {
                    detectionSystem.SetHidden(false);
                }
            }
        }
    }
}
