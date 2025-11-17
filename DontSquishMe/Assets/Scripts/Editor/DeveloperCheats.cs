using UnityEngine;
using DSM.Core;
using DSM.Gameplay;

namespace DSM.Editor
{
    public class DeveloperCheats : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool enableCheats = true;
        [SerializeField] private KeyCode toggleInvulnerability = KeyCode.F1;
        [SerializeField] private KeyCode refillSpray = KeyCode.F2;
        [SerializeField] private KeyCode spawnCrumb = KeyCode.F3;
        [SerializeField] private KeyCode teleportFly = KeyCode.F4;
        [SerializeField] private KeyCode toggleRole = KeyCode.F5;
        [SerializeField] private KeyCode restartMatch = KeyCode.F6;
        [SerializeField] private KeyCode addTime = KeyCode.F7;
        [SerializeField] private KeyCode endRound = KeyCode.F8;

        [Header("References")]
        [SerializeField] private GameObject crumbPrefab;
        [SerializeField] private Transform[] teleportPoints;

        private bool invulnerable;
        private int currentTeleportIndex;

        private void Update()
        {
            if (!enableCheats) return;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            HandleCheats();
#endif
        }

        private void HandleCheats()
        {
            if (Input.GetKeyDown(toggleInvulnerability))
            {
                ToggleInvulnerability();
            }

            if (Input.GetKeyDown(refillSpray))
            {
                RefillAllSpray();
            }

            if (Input.GetKeyDown(spawnCrumb))
            {
                SpawnCrumbAtCamera();
            }

            if (Input.GetKeyDown(teleportFly))
            {
                TeleportFlyToNextPoint();
            }

            if (Input.GetKeyDown(toggleRole))
            {
                SwapRole();
            }

            if (Input.GetKeyDown(restartMatch))
            {
                MatchManager.Instance?.RestartMatch();
            }

            if (Input.GetKeyDown(addTime))
            {
                AddTimeToRound();
            }

            if (Input.GetKeyDown(endRound))
            {
                EndRoundImmediately();
            }
        }

        private void ToggleInvulnerability()
        {
            invulnerable = !invulnerable;

            var healths = FindObjectsByType<Health>(FindObjectsSortMode.None);
            foreach (var health in healths)
            {
                health.SetInvulnerable(invulnerable);
            }

            Debug.Log($"[Cheats] Invulnerability: {invulnerable}");
        }

        private void RefillAllSpray()
        {
            var sprayTools = FindObjectsByType<SprayTool>(FindObjectsSortMode.None);
            foreach (var spray in sprayTools)
            {
                spray.RefillPressure();
            }

            Debug.Log("[Cheats] Refilled all spray cans");
        }

        private void SpawnCrumbAtCamera()
        {
            if (crumbPrefab == null)
            {
                Debug.LogWarning("[Cheats] No crumb prefab assigned");
                return;
            }

            Camera cam = Camera.main;
            if (cam == null) return;

            Vector3 spawnPos = cam.transform.position + cam.transform.forward * 2f;
            spawnPos.y = 0.1f; // Just above ground

            Instantiate(crumbPrefab, spawnPos, Quaternion.identity);
            Debug.Log("[Cheats] Spawned crumb");
        }

        private void TeleportFlyToNextPoint()
        {
            if (teleportPoints == null || teleportPoints.Length == 0)
            {
                Debug.LogWarning("[Cheats] No teleport points assigned");
                return;
            }

            var fly = FindFirstObjectByType<FlyController>();
            if (fly == null)
            {
                Debug.LogWarning("[Cheats] No fly found");
                return;
            }

            fly.transform.position = teleportPoints[currentTeleportIndex].position;
            currentTeleportIndex = (currentTeleportIndex + 1) % teleportPoints.Length;

            Debug.Log($"[Cheats] Teleported fly to point {currentTeleportIndex}");
        }

        private void SwapRole()
        {
            if (RoleManager.Instance == null) return;

            var currentRole = RoleManager.Instance.LocalPlayerRole;
            var newRole = currentRole == PlayerRole.Human ? PlayerRole.Fly : PlayerRole.Human;

            RoleManager.Instance.ResetRole();
            RoleManager.Instance.SelectRole(newRole);

            Debug.Log($"[Cheats] Swapped role to {newRole}");
        }

        private void AddTimeToRound()
        {
            var timer = FindFirstObjectByType<RoundTimer>();
            if (timer != null)
            {
                // Add 30 seconds
                var field = typeof(RoundTimer).GetField("timeRemaining",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (field != null)
                {
                    float currentTime = (float)field.GetValue(timer);
                    field.SetValue(timer, currentTime + 30f);
                }
            }

            Debug.Log("[Cheats] Added 30 seconds to timer");
        }

        private void EndRoundImmediately()
        {
            // End round with fly survival (time ran out)
            MatchManager.Instance?.EndRound(WinCondition.FlyTimeSurvival);
            Debug.Log("[Cheats] Ended round immediately");
        }

        public void SetCrumbPrefab(GameObject prefab)
        {
            crumbPrefab = prefab;
        }

        public void SetTeleportPoints(Transform[] points)
        {
            teleportPoints = points;
        }
    }
}
