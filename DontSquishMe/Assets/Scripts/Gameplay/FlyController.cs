using UnityEngine;
using UnityEngine.InputSystem;
using DSM.Core;

namespace DSM.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(CapsuleCollider))]
    public class FlyController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private FlyFlightSystem flightSystem;
        [SerializeField] private FlyLandingSystem landingSystem;
        [SerializeField] private AudioSource buzzAudioSource;

        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float dashSpeed = 8f;
        [SerializeField] private float dashDuration = 0.3f;
        [SerializeField] private float dashCooldown = 3f;
        [SerializeField] private float snapTurnAngle = 45f;

        private Rigidbody rb;
        private CapsuleCollider capsuleCollider;
        private Health health;

        private Vector2 moveInput;
        private Vector2 lookInput;
        private bool isDashing;
        private float dashTimer;
        private float dashCooldownTimer;
        private bool isFlying = true;
        private bool isSlowed;
        private float slowMultiplier = 1f;

        public bool IsFlying => isFlying;
        public bool IsDashing => isDashing;
        public float CurrentSpeed => rb != null ? rb.linearVelocity.magnitude : 0f;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            capsuleCollider = GetComponent<CapsuleCollider>();
            health = GetComponent<Health>();

            if (flightSystem == null)
                flightSystem = GetComponent<FlyFlightSystem>();
            if (landingSystem == null)
                landingSystem = GetComponent<FlyLandingSystem>();
        }

        private void Start()
        {
            ApplyConfigSettings();
            SetupCollider();

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void ApplyConfigSettings()
        {
            if (MatchManager.Instance?.Config == null) return;

            var config = MatchManager.Instance.Config;
            moveSpeed = config.flyMoveSpeed;
            dashSpeed = config.flyDashSpeed;
            dashDuration = config.flyDashDuration;
            dashCooldown = config.flyDashCooldown;
            snapTurnAngle = config.flySnapTurnAngle;
            transform.localScale = Vector3.one * config.flyScale;
        }

        private void SetupCollider()
        {
            if (capsuleCollider != null)
            {
                capsuleCollider.radius = 0.05f;
                capsuleCollider.height = 0.1f;
            }

            if (rb != null)
            {
                rb.mass = 0.001f;
                rb.linearDamping = 2f;
                rb.angularDamping = 5f;
                rb.useGravity = !isFlying;
            }

            gameObject.layer = LayerMask.NameToLayer("Fly");
        }

        private void Update()
        {
            HandleDashCooldown();
            UpdateBuzzSound();
        }

        private void FixedUpdate()
        {
            if (isDashing)
            {
                HandleDash();
            }
            else if (isFlying && flightSystem != null)
            {
                flightSystem.HandleFlight(moveInput, lookInput);
            }
            else if (!isFlying && landingSystem != null)
            {
                landingSystem.HandleLandedMovement(moveInput);
            }
        }

        public void OnMove(InputValue value)
        {
            moveInput = value.Get<Vector2>();
        }

        public void OnLook(InputValue value)
        {
            lookInput = value.Get<Vector2>();
        }

        public void OnDash(InputValue value)
        {
            if (value.isPressed && !isDashing && dashCooldownTimer <= 0)
            {
                StartDash();
            }
        }

        public void OnToggleFlight(InputValue value)
        {
            if (value.isPressed)
            {
                if (isFlying)
                {
                    TryLand();
                }
                else
                {
                    TakeOff();
                }
            }
        }

        public void OnSnapTurnLeft(InputValue value)
        {
            if (value.isPressed)
            {
                transform.Rotate(0, -snapTurnAngle, 0);
            }
        }

        public void OnSnapTurnRight(InputValue value)
        {
            if (value.isPressed)
            {
                transform.Rotate(0, snapTurnAngle, 0);
            }
        }

        private void StartDash()
        {
            isDashing = true;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;

            Vector3 dashDirection = cameraTransform != null
                ? cameraTransform.forward
                : transform.forward;

            rb.linearVelocity = dashDirection * dashSpeed * slowMultiplier;

            Debug.Log("[FlyController] Dash started!");
        }

        private void HandleDash()
        {
            dashTimer -= Time.fixedDeltaTime;
            if (dashTimer <= 0)
            {
                isDashing = false;
                Debug.Log("[FlyController] Dash ended");
            }
        }

        private void HandleDashCooldown()
        {
            if (dashCooldownTimer > 0)
            {
                dashCooldownTimer -= Time.deltaTime;
            }
        }

        private void TryLand()
        {
            if (landingSystem != null && landingSystem.CanLand())
            {
                isFlying = false;
                rb.useGravity = true;
                landingSystem.Land();
                Debug.Log("[FlyController] Landed on surface");
            }
        }

        private void TakeOff()
        {
            isFlying = true;
            rb.useGravity = false;
            if (landingSystem != null)
            {
                landingSystem.TakeOff();
            }
            Debug.Log("[FlyController] Taking off!");
        }

        public void ApplySlow(float multiplier)
        {
            isSlowed = true;
            slowMultiplier = multiplier;
        }

        public void RemoveSlow()
        {
            isSlowed = false;
            slowMultiplier = 1f;
        }

        private void UpdateBuzzSound()
        {
            if (buzzAudioSource == null) return;

            if (MatchManager.Instance?.Config == null) return;

            var config = MatchManager.Instance.Config;
            float speedPercent = CurrentSpeed / dashSpeed;
            buzzAudioSource.pitch = Mathf.Lerp(
                config.flyBuzzMinPitch,
                config.flyBuzzMaxPitch,
                speedPercent
            );
        }

        public float GetDashCooldownPercent()
        {
            return dashCooldownTimer / dashCooldown;
        }
    }
}
