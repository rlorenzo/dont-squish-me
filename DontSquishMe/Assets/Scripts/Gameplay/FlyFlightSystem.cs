using UnityEngine;
using DSM.Core;

namespace DSM.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    public class FlyFlightSystem : MonoBehaviour
    {
        [Header("Flight Settings")]
        [SerializeField] private float thrustForce = 5f;
        [SerializeField] private float pitchSpeed = 100f;
        [SerializeField] private float yawSpeed = 100f;
        [SerializeField] private float rollSpeed = 50f;
        [SerializeField] private float maxSpeed = 10f;
        [SerializeField] private float hoverForce = 9.81f;

        [Header("Stamina")]
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaDrainRate = 20f;
        [SerializeField] private float staminaRegenRate = 15f;
        [SerializeField] private float minStaminaToFly = 10f;

        [Header("Arcade Mode")]
        [SerializeField] private bool arcadeFlightMode = false;
        [SerializeField] private float arcadeMoveSpeed = 3f;

        private Rigidbody rb;
        private float currentStamina;
        private bool canFly = true;
        private float thrustInput;

        public float CurrentStamina => currentStamina;
        public float MaxStamina => maxStamina;
        public float StaminaPercent => currentStamina / maxStamina;
        public bool CanFly => canFly;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            currentStamina = maxStamina;
        }

        private void Start()
        {
            ApplyConfigSettings();
        }

        private void ApplyConfigSettings()
        {
            if (MatchManager.Instance?.Config == null) return;

            var config = MatchManager.Instance.Config;
            maxStamina = config.flyStaminaMax;
            staminaDrainRate = config.flyStaminaDrainRate;
            staminaRegenRate = config.flyStaminaRegenRate;
            thrustForce = config.flyFlightSpeed;
            currentStamina = maxStamina;
        }

        public void HandleFlight(Vector2 moveInput, Vector2 lookInput)
        {
            if (!canFly)
            {
                RegenerateStamina();
                return;
            }

            if (arcadeFlightMode)
            {
                HandleArcadeFlight(moveInput, lookInput);
            }
            else
            {
                HandleRealisticFlight(moveInput, lookInput);
            }

            DrainStamina();
            ClampVelocity();
        }

        private void HandleRealisticFlight(Vector2 moveInput, Vector2 lookInput)
        {
            // Pitch (up/down rotation) - left stick Y
            float pitch = -moveInput.y * pitchSpeed * Time.fixedDeltaTime;
            // Yaw (left/right rotation) - left stick X
            float yaw = moveInput.x * yawSpeed * Time.fixedDeltaTime;
            // Roll - right stick X
            float roll = -lookInput.x * rollSpeed * Time.fixedDeltaTime;

            transform.Rotate(pitch, yaw, roll, Space.Self);

            // Thrust - continuous when flying
            thrustInput = Mathf.Max(0, lookInput.y);
            if (thrustInput > 0.1f)
            {
                Vector3 thrust = transform.forward * thrustForce * thrustInput;
                rb.AddForce(thrust, ForceMode.Acceleration);
            }

            // Hover force to counteract gravity
            rb.AddForce(Vector3.up * hoverForce * 0.5f, ForceMode.Acceleration);
        }

        private void HandleArcadeFlight(Vector2 moveInput, Vector2 lookInput)
        {
            // Simplified directional control
            Vector3 moveDirection = Vector3.zero;

            // Forward/back based on camera
            moveDirection += transform.forward * moveInput.y;
            moveDirection += transform.right * moveInput.x;

            // Up/down based on look input Y
            moveDirection += transform.up * lookInput.y;

            // Yaw rotation
            transform.Rotate(0, lookInput.x * yawSpeed * Time.fixedDeltaTime, 0);

            rb.AddForce(moveDirection.normalized * arcadeMoveSpeed, ForceMode.Acceleration);
            rb.AddForce(Vector3.up * hoverForce * 0.3f, ForceMode.Acceleration);
        }

        private void DrainStamina()
        {
            currentStamina -= staminaDrainRate * Time.fixedDeltaTime;

            if (currentStamina <= 0)
            {
                currentStamina = 0;
                canFly = false;
                Debug.Log("[FlyFlightSystem] Out of stamina!");
            }
        }

        private void RegenerateStamina()
        {
            currentStamina += staminaRegenRate * Time.fixedDeltaTime;
            currentStamina = Mathf.Min(currentStamina, maxStamina);

            if (!canFly && currentStamina >= minStaminaToFly)
            {
                canFly = true;
                Debug.Log("[FlyFlightSystem] Stamina recovered, can fly again");
            }
        }

        private void ClampVelocity()
        {
            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }

        public void RestoreStamina(float amount)
        {
            currentStamina = Mathf.Min(currentStamina + amount, maxStamina);
        }

        public void SetArcadeMode(bool enabled)
        {
            arcadeFlightMode = enabled;
        }

        public void OnLanded()
        {
            if (MatchManager.Instance?.Config != null)
            {
                RestoreStamina(MatchManager.Instance.Config.flyLandStaminaBonus);
            }
        }
    }
}
