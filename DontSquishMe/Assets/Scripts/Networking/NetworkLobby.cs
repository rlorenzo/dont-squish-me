using UnityEngine;
using Unity.Netcode;
using System;
using System.Collections.Generic;
using DSM.Core;

namespace DSM.Networking
{
    public class NetworkLobby : MonoBehaviour
    {
        public static NetworkLobby Instance { get; private set; }

        [SerializeField] private string currentSessionId;
        [SerializeField] private int maxPlayers = 2;

        private List<LobbyPlayer> connectedPlayers = new List<LobbyPlayer>();
        private bool isHost;

        public string SessionId => currentSessionId;
        public bool IsHost => isHost;
        public int ConnectedPlayerCount => connectedPlayers.Count;
        public List<LobbyPlayer> ConnectedPlayers => connectedPlayers;

        public event Action<string> OnSessionCreated;
        public event Action<string> OnSessionJoined;
        public event Action<LobbyPlayer> OnPlayerJoined;
        public event Action<LobbyPlayer> OnPlayerLeft;
        public event Action OnLobbyFull;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;
            }
        }

        private void OnDestroy()
        {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
                NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
            }
        }

        public void CreateSession()
        {
            if (NetworkManager.Singleton == null)
            {
                Debug.LogError("[NetworkLobby] NetworkManager not found!");
                return;
            }

            currentSessionId = GenerateSessionId();
            isHost = true;

            NetworkManager.Singleton.StartHost();

            // Add host as first player
            var hostPlayer = new LobbyPlayer
            {
                ClientId = NetworkManager.Singleton.LocalClientId,
                PlayerName = "Host",
                IsReady = false,
                SelectedRole = PlayerRole.None
            };
            connectedPlayers.Add(hostPlayer);

            Debug.Log($"[NetworkLobby] Session created: {currentSessionId}");
            OnSessionCreated?.Invoke(currentSessionId);
        }

        public void JoinSession(string sessionId)
        {
            if (NetworkManager.Singleton == null)
            {
                Debug.LogError("[NetworkLobby] NetworkManager not found!");
                return;
            }

            currentSessionId = sessionId;
            isHost = false;

            NetworkManager.Singleton.StartClient();

            Debug.Log($"[NetworkLobby] Joining session: {sessionId}");
            OnSessionJoined?.Invoke(sessionId);
        }

        public void LeaveSession()
        {
            if (NetworkManager.Singleton == null) return;

            if (isHost)
            {
                NetworkManager.Singleton.Shutdown();
            }
            else
            {
                NetworkManager.Singleton.Shutdown();
            }

            connectedPlayers.Clear();
            currentSessionId = string.Empty;
            isHost = false;

            Debug.Log("[NetworkLobby] Left session");
        }

        private void OnClientConnected(ulong clientId)
        {
            Debug.Log($"[NetworkLobby] Client connected: {clientId}");

            if (!isHost) return;

            if (connectedPlayers.Count >= maxPlayers)
            {
                // Kick the client - lobby is full
                NetworkManager.Singleton.DisconnectClient(clientId);
                return;
            }

            var newPlayer = new LobbyPlayer
            {
                ClientId = clientId,
                PlayerName = $"Player {clientId}",
                IsReady = false,
                SelectedRole = PlayerRole.None
            };

            connectedPlayers.Add(newPlayer);
            OnPlayerJoined?.Invoke(newPlayer);

            if (connectedPlayers.Count >= maxPlayers)
            {
                OnLobbyFull?.Invoke();
            }
        }

        private void OnClientDisconnected(ulong clientId)
        {
            Debug.Log($"[NetworkLobby] Client disconnected: {clientId}");

            var player = connectedPlayers.Find(p => p.ClientId == clientId);
            if (player != null)
            {
                connectedPlayers.Remove(player);
                OnPlayerLeft?.Invoke(player);
            }
        }

        public void SetPlayerReady(ulong clientId, bool ready)
        {
            var player = connectedPlayers.Find(p => p.ClientId == clientId);
            if (player != null)
            {
                player.IsReady = ready;
            }
        }

        public void SetPlayerRole(ulong clientId, PlayerRole role)
        {
            var player = connectedPlayers.Find(p => p.ClientId == clientId);
            if (player != null)
            {
                // Check if role is already taken
                var existingPlayer = connectedPlayers.Find(p => p.SelectedRole == role && p.ClientId != clientId);
                if (existingPlayer != null)
                {
                    Debug.LogWarning($"[NetworkLobby] Role {role} is already taken by {existingPlayer.PlayerName}");
                    return;
                }

                player.SelectedRole = role;
                Debug.Log($"[NetworkLobby] Player {clientId} selected role: {role}");
            }
        }

        public bool AreAllPlayersReady()
        {
            if (connectedPlayers.Count < 2) return false;

            foreach (var player in connectedPlayers)
            {
                if (!player.IsReady || player.SelectedRole == PlayerRole.None)
                {
                    return false;
                }
            }

            // Check that both roles are selected
            bool hasHuman = connectedPlayers.Exists(p => p.SelectedRole == PlayerRole.Human);
            bool hasFly = connectedPlayers.Exists(p => p.SelectedRole == PlayerRole.Fly);

            return hasHuman && hasFly;
        }

        public void StartMatch()
        {
            if (!isHost)
            {
                Debug.LogError("[NetworkLobby] Only host can start the match!");
                return;
            }

            if (!AreAllPlayersReady())
            {
                Debug.LogWarning("[NetworkLobby] Not all players are ready!");
                return;
            }

            Debug.Log("[NetworkLobby] Starting match...");

            // Set local role
            var localPlayer = connectedPlayers.Find(p => p.ClientId == NetworkManager.Singleton.LocalClientId);
            if (localPlayer != null)
            {
                RoleManager.Instance.SelectRole(localPlayer.SelectedRole);
            }

            MatchManager.Instance.StartMatch();
        }

        private string GenerateSessionId()
        {
            return Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }

        public List<string> GetAvailableSessions()
        {
            // In a real implementation, this would query a backend or use Steam lobbies
            // For POC, return empty list
            return new List<string>();
        }
    }

    [Serializable]
    public class LobbyPlayer
    {
        public ulong ClientId;
        public string PlayerName;
        public bool IsReady;
        public PlayerRole SelectedRole;
    }
}
