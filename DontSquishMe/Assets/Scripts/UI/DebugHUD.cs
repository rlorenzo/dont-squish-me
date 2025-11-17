using UnityEngine;
using TMPro;
using DSM.Core;
using DSM.Networking;

namespace DSM.UI
{
    public class DebugHUD : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI fpsText;
        [SerializeField] private TextMeshProUGUI roleText;
        [SerializeField] private TextMeshProUGUI sessionText;
        [SerializeField] private TextMeshProUGUI pingText;
        [SerializeField] private TextMeshProUGUI frameTimeText;
        [SerializeField] private TextMeshProUGUI stateText;

        [Header("Settings")]
        [SerializeField] private float updateInterval = 0.5f;

        private float deltaTime;
        private float updateTimer;
        private int frameCount;
        private float accumulatedTime;

        private void Update()
        {
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
            frameCount++;
            accumulatedTime += Time.unscaledDeltaTime;

            updateTimer += Time.unscaledDeltaTime;
            if (updateTimer >= updateInterval)
            {
                UpdateDisplay();
                updateTimer = 0;
            }
        }

        private void UpdateDisplay()
        {
            UpdateFPS();
            UpdateRole();
            UpdateSession();
            UpdatePing();
            UpdateFrameTime();
            UpdateGameState();
        }

        private void UpdateFPS()
        {
            if (fpsText == null) return;

            float fps = frameCount / accumulatedTime;
            frameCount = 0;
            accumulatedTime = 0;

            fpsText.text = $"FPS: {Mathf.RoundToInt(fps)}";

            // Color code based on performance
            if (fps >= 90)
            {
                fpsText.color = Color.green;
            }
            else if (fps >= 60)
            {
                fpsText.color = Color.yellow;
            }
            else
            {
                fpsText.color = Color.red;
            }
        }

        private void UpdateRole()
        {
            if (roleText == null || RoleManager.Instance == null) return;

            roleText.text = $"Role: {RoleManager.Instance.LocalPlayerRole}";
        }

        private void UpdateSession()
        {
            if (sessionText == null) return;

            if (NetworkLobby.Instance != null && !string.IsNullOrEmpty(NetworkLobby.Instance.SessionId))
            {
                sessionText.text = $"Session: {NetworkLobby.Instance.SessionId}";
            }
            else
            {
                sessionText.text = "Session: Offline";
            }
        }

        private void UpdatePing()
        {
            if (pingText == null) return;

            if (Unity.Netcode.NetworkManager.Singleton != null &&
                Unity.Netcode.NetworkManager.Singleton.IsConnectedClient)
            {
                // Note: Actual ping would require custom implementation
                pingText.text = "Ping: N/A";
            }
            else
            {
                pingText.text = "Ping: --";
            }
        }

        private void UpdateFrameTime()
        {
            if (frameTimeText == null) return;

            float msec = deltaTime * 1000.0f;
            frameTimeText.text = $"Frame: {msec:0.0} ms";
        }

        private void UpdateGameState()
        {
            if (stateText == null || MatchManager.Instance == null) return;

            stateText.text = $"State: {MatchManager.Instance.CurrentState}";
        }

        public void ToggleVisibility()
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }
    }
}
