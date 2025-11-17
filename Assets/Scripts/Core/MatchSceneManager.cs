using UnityEngine;
using DSM.Gameplay;
using DSM.Networking;
using DSM.UI;
using DSM.Editor;

namespace DSM.Core
{
    public class MatchSceneManager : MonoBehaviour
    {
        [Header("Spawn Points")]
        [SerializeField] private Transform humanSpawnPoint;
        [SerializeField] private Transform flySpawnPoint;

        [Header("Player Prefabs")]
        [SerializeField] private GameObject humanPlayerPrefab;
        [SerializeField] private GameObject flyPlayerPrefab;

        [Header("Environment")]
        [SerializeField] private CollectibleCrumb[] crumbs;
        [SerializeField] private HidingSpot[] hidingSpots;
        [SerializeField] private Transform[] teleportPoints;

        [Header("UI")]
        [SerializeField] private GameHUD gameHUD;
        [SerializeField] private PauseMenu pauseMenu;
        [SerializeField] private RoundEndUI roundEndUI;
        [SerializeField] private DebugHUD debugHUD;

        [Header("Managers")]
        [SerializeField] private RoundTimer roundTimer;
        [SerializeField] private NetworkSpawner networkSpawner;
        [SerializeField] private DeveloperCheats developerCheats;
        [SerializeField] private PerformanceMeter performanceMeter;

        private void Start()
        {
            SetupMatch();
        }

        private void SetupMatch()
        {
            Debug.Log("[MatchSceneManager] Setting up match...");

            // Setup network spawner
            if (networkSpawner != null)
            {
                networkSpawner.SetSpawnPoints(humanSpawnPoint, flySpawnPoint);
                networkSpawner.SetPrefabs(humanPlayerPrefab, flyPlayerPrefab);
            }

            // Setup developer cheats
            if (developerCheats != null && crumbs.Length > 0)
            {
                developerCheats.SetCrumbPrefab(crumbs[0].gameObject);
                developerCheats.SetTeleportPoints(teleportPoints);
            }

            // Spawn local player if in offline mode
            if (NetworkLobby.Instance == null || string.IsNullOrEmpty(NetworkLobby.Instance.SessionId))
            {
                SpawnLocalPlayer();
            }

            // Notify match manager that scene is ready
            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.OnMatchSceneLoaded();
            }

            Debug.Log("[MatchSceneManager] Match setup complete");
        }

        private void SpawnLocalPlayer()
        {
            if (RoleManager.Instance == null) return;

            var role = RoleManager.Instance.LocalPlayerRole;
            if (role == PlayerRole.None)
            {
                Debug.LogError("[MatchSceneManager] No role selected!");
                return;
            }

            GameObject prefab = role == PlayerRole.Human ? humanPlayerPrefab : flyPlayerPrefab;
            Transform spawnPoint = role == PlayerRole.Human ? humanSpawnPoint : flySpawnPoint;

            if (prefab == null)
            {
                Debug.LogError($"[MatchSceneManager] No prefab for role: {role}");
                return;
            }

            Vector3 position = spawnPoint != null ? spawnPoint.position : Vector3.zero;
            Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

            var player = Instantiate(prefab, position, rotation);

            // Setup HUD references
            if (gameHUD != null && role == PlayerRole.Fly)
            {
                var flightSystem = player.GetComponent<FlyFlightSystem>();
                var detectionSystem = player.GetComponent<DetectionSystem>();
                gameHUD.SetReferences(flightSystem, null, detectionSystem);
            }
            else if (gameHUD != null && role == PlayerRole.Human)
            {
                var sprayTool = player.GetComponentInChildren<SprayTool>();
                gameHUD.SetReferences(null, sprayTool, null);
            }

            Debug.Log($"[MatchSceneManager] Spawned local {role} player");
        }

        public void AddCrumb(CollectibleCrumb crumb)
        {
            // Dynamically add a crumb to tracking
            var list = new System.Collections.Generic.List<CollectibleCrumb>(crumbs);
            list.Add(crumb);
            crumbs = list.ToArray();
        }

        public CollectibleCrumb[] GetCrumbs()
        {
            return crumbs;
        }

        public HidingSpot[] GetHidingSpots()
        {
            return hidingSpots;
        }

        public Transform GetNestLocation()
        {
            foreach (var spot in hidingSpots)
            {
                if (spot.IsNestLocation)
                {
                    return spot.SpawnPoint;
                }
            }
            return null;
        }
    }
}
