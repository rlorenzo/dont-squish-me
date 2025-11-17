using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DSM.Core;
using DSM.Networking;

namespace DSM.UI
{
    public class LobbyUI : MonoBehaviour
    {
        [Header("Role Selection")]
        [SerializeField] private Button humanRoleButton;
        [SerializeField] private Button flyRoleButton;
        [SerializeField] private TextMeshProUGUI selectedRoleText;

        [Header("Session Controls")]
        [SerializeField] private Button hostButton;
        [SerializeField] private Button joinButton;
        [SerializeField] private TMP_InputField sessionIdInput;
        [SerializeField] private TextMeshProUGUI sessionIdDisplay;

        [Header("Ready")]
        [SerializeField] private Button readyButton;
        [SerializeField] private TextMeshProUGUI readyStatusText;
        [SerializeField] private Button startMatchButton;

        [Header("Info")]
        [SerializeField] private TextMeshProUGUI playerCountText;
        [SerializeField] private TextMeshProUGUI statusText;

        private bool isReady;

        private void Start()
        {
            SetupButtons();
            UpdateUI();

            if (NetworkLobby.Instance != null)
            {
                NetworkLobby.Instance.OnSessionCreated += OnSessionCreated;
                NetworkLobby.Instance.OnSessionJoined += OnSessionJoined;
                NetworkLobby.Instance.OnPlayerJoined += OnPlayerJoined;
                NetworkLobby.Instance.OnPlayerLeft += OnPlayerLeft;
            }
        }

        private void OnDestroy()
        {
            if (NetworkLobby.Instance != null)
            {
                NetworkLobby.Instance.OnSessionCreated -= OnSessionCreated;
                NetworkLobby.Instance.OnSessionJoined -= OnSessionJoined;
                NetworkLobby.Instance.OnPlayerJoined -= OnPlayerJoined;
                NetworkLobby.Instance.OnPlayerLeft -= OnPlayerLeft;
            }
        }

        private void SetupButtons()
        {
            if (humanRoleButton != null)
            {
                humanRoleButton.onClick.AddListener(() => SelectRole(PlayerRole.Human));
            }

            if (flyRoleButton != null)
            {
                flyRoleButton.onClick.AddListener(() => SelectRole(PlayerRole.Fly));
            }

            if (hostButton != null)
            {
                hostButton.onClick.AddListener(HostGame);
            }

            if (joinButton != null)
            {
                joinButton.onClick.AddListener(JoinGame);
            }

            if (readyButton != null)
            {
                readyButton.onClick.AddListener(ToggleReady);
            }

            if (startMatchButton != null)
            {
                startMatchButton.onClick.AddListener(StartMatch);
                startMatchButton.interactable = false;
            }
        }

        private void SelectRole(PlayerRole role)
        {
            if (RoleManager.Instance != null)
            {
                RoleManager.Instance.ResetRole();
                RoleManager.Instance.SelectRole(role);

                if (selectedRoleText != null)
                {
                    selectedRoleText.text = $"Selected: {role}";
                }

                // Update network lobby if connected
                if (NetworkLobby.Instance != null && Unity.Netcode.NetworkManager.Singleton != null)
                {
                    NetworkLobby.Instance.SetPlayerRole(
                        Unity.Netcode.NetworkManager.Singleton.LocalClientId,
                        role
                    );
                }

                UpdateUI();
            }
        }

        private void HostGame()
        {
            if (NetworkLobby.Instance != null)
            {
                NetworkLobby.Instance.CreateSession();
            }
            else
            {
                // Offline mode - just start match directly
                if (statusText != null)
                {
                    statusText.text = "Offline Mode - Select role and start";
                }
                UpdateUI();
            }
        }

        private void JoinGame()
        {
            if (NetworkLobby.Instance == null || sessionIdInput == null) return;

            string sessionId = sessionIdInput.text.Trim().ToUpper();
            if (string.IsNullOrEmpty(sessionId))
            {
                if (statusText != null)
                {
                    statusText.text = "Please enter a session ID";
                }
                return;
            }

            NetworkLobby.Instance.JoinSession(sessionId);
        }

        private void ToggleReady()
        {
            isReady = !isReady;

            if (readyStatusText != null)
            {
                readyStatusText.text = isReady ? "READY" : "Not Ready";
                readyStatusText.color = isReady ? Color.green : Color.red;
            }

            if (NetworkLobby.Instance != null && Unity.Netcode.NetworkManager.Singleton != null)
            {
                NetworkLobby.Instance.SetPlayerReady(
                    Unity.Netcode.NetworkManager.Singleton.LocalClientId,
                    isReady
                );
            }

            UpdateUI();
        }

        private void StartMatch()
        {
            if (RoleManager.Instance?.LocalPlayerRole == PlayerRole.None)
            {
                if (statusText != null)
                {
                    statusText.text = "Please select a role first!";
                }
                return;
            }

            if (NetworkLobby.Instance != null && NetworkLobby.Instance.IsHost)
            {
                if (NetworkLobby.Instance.AreAllPlayersReady())
                {
                    NetworkLobby.Instance.StartMatch();
                }
                else
                {
                    if (statusText != null)
                    {
                        statusText.text = "Not all players are ready!";
                    }
                }
            }
            else
            {
                // Offline mode
                MatchManager.Instance?.StartMatch();
            }
        }

        private void OnSessionCreated(string sessionId)
        {
            if (sessionIdDisplay != null)
            {
                sessionIdDisplay.text = $"Session: {sessionId}";
            }

            if (statusText != null)
            {
                statusText.text = "Session created. Waiting for players...";
            }

            UpdateUI();
        }

        private void OnSessionJoined(string sessionId)
        {
            if (sessionIdDisplay != null)
            {
                sessionIdDisplay.text = $"Joined: {sessionId}";
            }

            if (statusText != null)
            {
                statusText.text = "Joined session. Select your role.";
            }

            UpdateUI();
        }

        private void OnPlayerJoined(LobbyPlayer player)
        {
            UpdateUI();

            if (statusText != null)
            {
                statusText.text = $"{player.PlayerName} joined";
            }
        }

        private void OnPlayerLeft(LobbyPlayer player)
        {
            UpdateUI();

            if (statusText != null)
            {
                statusText.text = $"{player.PlayerName} left";
            }
        }

        private void UpdateUI()
        {
            // Update player count
            if (playerCountText != null && NetworkLobby.Instance != null)
            {
                playerCountText.text = $"Players: {NetworkLobby.Instance.ConnectedPlayerCount}/2";
            }

            // Update start button
            if (startMatchButton != null)
            {
                bool canStart = RoleManager.Instance?.LocalPlayerRole != PlayerRole.None;

                if (NetworkLobby.Instance != null)
                {
                    canStart = canStart && NetworkLobby.Instance.IsHost && NetworkLobby.Instance.AreAllPlayersReady();
                }

                startMatchButton.interactable = canStart;
            }
        }
    }
}
