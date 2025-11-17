using UnityEngine;
using Unity.Netcode;
using DSM.Core;
using DSM.Gameplay;

namespace DSM.Networking
{
    public class NetworkSpawner : NetworkBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] private GameObject humanPlayerPrefab;
        [SerializeField] private GameObject flyPlayerPrefab;

        [Header("Spawn Points")]
        [SerializeField] private Transform humanSpawnPoint;
        [SerializeField] private Transform flySpawnPoint;

        public static NetworkSpawner Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            if (IsServer)
            {
                GameEvents.OnMatchStarted += OnMatchStarted;
            }
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();

            if (IsServer)
            {
                GameEvents.OnMatchStarted -= OnMatchStarted;
            }
        }

        private void OnMatchStarted()
        {
            if (!IsServer) return;

            Debug.Log("[NetworkSpawner] Spawning players...");

            // Spawn players based on their selected roles
            if (NetworkLobby.Instance != null)
            {
                foreach (var player in NetworkLobby.Instance.ConnectedPlayers)
                {
                    SpawnPlayerForClient(player.ClientId, player.SelectedRole);
                }
            }
            else
            {
                // Offline mode - spawn based on local role
                var localRole = RoleManager.Instance.LocalPlayerRole;
                SpawnPlayerLocal(localRole);
            }
        }

        private void SpawnPlayerForClient(ulong clientId, PlayerRole role)
        {
            GameObject prefab = role == PlayerRole.Human ? humanPlayerPrefab : flyPlayerPrefab;
            Transform spawnPoint = role == PlayerRole.Human ? humanSpawnPoint : flySpawnPoint;

            if (prefab == null)
            {
                Debug.LogError($"[NetworkSpawner] No prefab assigned for role: {role}");
                return;
            }

            Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : Vector3.zero;
            Quaternion spawnRotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

            GameObject playerObject = Instantiate(prefab, spawnPosition, spawnRotation);
            var networkObject = playerObject.GetComponent<NetworkObject>();

            if (networkObject != null)
            {
                networkObject.SpawnAsPlayerObject(clientId);
                Debug.Log($"[NetworkSpawner] Spawned {role} player for client {clientId}");
            }
            else
            {
                Debug.LogError($"[NetworkSpawner] Prefab missing NetworkObject component: {prefab.name}");
                Destroy(playerObject);
            }
        }

        private void SpawnPlayerLocal(PlayerRole role)
        {
            GameObject prefab = role == PlayerRole.Human ? humanPlayerPrefab : flyPlayerPrefab;
            Transform spawnPoint = role == PlayerRole.Human ? humanSpawnPoint : flySpawnPoint;

            if (prefab == null)
            {
                Debug.LogError($"[NetworkSpawner] No prefab assigned for role: {role}");
                return;
            }

            Vector3 spawnPosition = spawnPoint != null ? spawnPoint.position : Vector3.zero;
            Quaternion spawnRotation = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;

            GameObject playerObject = Instantiate(prefab, spawnPosition, spawnRotation);
            Debug.Log($"[NetworkSpawner] Spawned local {role} player");
        }

        public void SetSpawnPoints(Transform humanSpawn, Transform flySpawn)
        {
            humanSpawnPoint = humanSpawn;
            flySpawnPoint = flySpawn;
        }

        public void SetPrefabs(GameObject humanPrefab, GameObject flyPrefab)
        {
            humanPlayerPrefab = humanPrefab;
            flyPlayerPrefab = flyPrefab;
        }
    }
}
