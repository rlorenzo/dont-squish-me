using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DSM.Core;
using DSM.Gameplay;

namespace DSM.UI
{
    public class GameHUD : MonoBehaviour
    {
        [Header("Timer")]
        [SerializeField] private TextMeshProUGUI timerText;

        [Header("Health")]
        [SerializeField] private Slider healthSlider;
        [SerializeField] private TextMeshProUGUI healthText;

        [Header("Stamina")]
        [SerializeField] private Slider staminaSlider;
        [SerializeField] private TextMeshProUGUI staminaText;

        [Header("Crumbs")]
        [SerializeField] private TextMeshProUGUI crumbsText;

        [Header("Detection")]
        [SerializeField] private Image seenIndicator;
        [SerializeField] private Image heardIndicator;
        [SerializeField] private TextMeshProUGUI detectionText;

        [Header("Spray")]
        [SerializeField] private Slider sprayPressureSlider;
        [SerializeField] private TextMeshProUGUI sprayText;

        [Header("Role")]
        [SerializeField] private TextMeshProUGUI roleText;

        private RoundTimer roundTimer;
        private FlyFlightSystem flightSystem;
        private SprayTool sprayTool;
        private DetectionSystem detectionSystem;

        private void Start()
        {
            GameEvents.OnTimerUpdated += UpdateTimer;
            GameEvents.OnFlyHealthChanged += UpdateHealth;
            GameEvents.OnCrumbsCollected += UpdateCrumbs;

            roundTimer = FindFirstObjectByType<RoundTimer>();

            UpdateRoleDisplay();
            InitializeCrumbs();
        }

        private void OnDestroy()
        {
            GameEvents.OnTimerUpdated -= UpdateTimer;
            GameEvents.OnFlyHealthChanged -= UpdateHealth;
            GameEvents.OnCrumbsCollected -= UpdateCrumbs;
        }

        private void Update()
        {
            UpdateStamina();
            UpdateDetection();
            UpdateSprayPressure();
        }

        public void SetReferences(FlyFlightSystem flight, SprayTool spray, DetectionSystem detection)
        {
            flightSystem = flight;
            sprayTool = spray;
            detectionSystem = detection;
        }

        private void UpdateTimer(float timeRemaining)
        {
            if (timerText == null) return;

            int minutes = Mathf.FloorToInt(timeRemaining / 60f);
            int seconds = Mathf.FloorToInt(timeRemaining % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";

            // Flash when low
            if (timeRemaining <= 30f)
            {
                timerText.color = Color.Lerp(Color.red, Color.white, Mathf.PingPong(Time.time * 2f, 1f));
            }
            else
            {
                timerText.color = Color.white;
            }
        }

        private void UpdateHealth(float healthPercent)
        {
            if (healthSlider != null)
            {
                healthSlider.value = healthPercent;
            }

            if (healthText != null)
            {
                healthText.text = $"Health: {Mathf.RoundToInt(healthPercent * 100)}%";
            }
        }

        private void UpdateStamina()
        {
            if (flightSystem == null) return;

            if (staminaSlider != null)
            {
                staminaSlider.value = flightSystem.StaminaPercent;
            }

            if (staminaText != null)
            {
                staminaText.text = $"Stamina: {Mathf.RoundToInt(flightSystem.StaminaPercent * 100)}%";
            }
        }

        private void UpdateCrumbs(int current, int total)
        {
            if (crumbsText != null)
            {
                crumbsText.text = $"Crumbs: {current}/{total}";
            }
        }

        private void InitializeCrumbs()
        {
            if (crumbsText != null && MatchManager.Instance?.Config != null)
            {
                crumbsText.text = $"Crumbs: 0/{MatchManager.Instance.Config.crumbsToWin}";
            }
        }

        private void UpdateDetection()
        {
            if (detectionSystem == null) return;

            if (seenIndicator != null)
            {
                seenIndicator.color = detectionSystem.IsSeen ? Color.red : Color.gray;
            }

            if (heardIndicator != null)
            {
                heardIndicator.color = detectionSystem.IsHeard ? Color.yellow : Color.gray;
            }

            if (detectionText != null)
            {
                if (detectionSystem.IsHidden)
                {
                    detectionText.text = "HIDDEN";
                    detectionText.color = Color.green;
                }
                else if (detectionSystem.IsSeen)
                {
                    detectionText.text = "SPOTTED!";
                    detectionText.color = Color.red;
                }
                else if (detectionSystem.IsHeard)
                {
                    detectionText.text = "HEARD!";
                    detectionText.color = Color.yellow;
                }
                else
                {
                    detectionText.text = "Safe";
                    detectionText.color = Color.white;
                }
            }
        }

        private void UpdateSprayPressure()
        {
            if (sprayTool == null) return;

            if (sprayPressureSlider != null)
            {
                sprayPressureSlider.value = sprayTool.PressurePercent;
            }

            if (sprayText != null)
            {
                sprayText.text = $"Spray: {Mathf.RoundToInt(sprayTool.PressurePercent * 100)}%";
            }
        }

        private void UpdateRoleDisplay()
        {
            if (roleText == null || RoleManager.Instance == null) return;

            roleText.text = $"Role: {RoleManager.Instance.LocalPlayerRole}";
        }
    }
}
