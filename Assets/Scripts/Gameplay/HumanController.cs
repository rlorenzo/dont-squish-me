using UnityEngine;
using UnityEngine.InputSystem;
using DSM.Core;

namespace DSM.Gameplay
{
    public class HumanController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private CharacterController characterController;
        [SerializeField] private SwatterTool swatterTool;
        [SerializeField] private SprayTool sprayTool;
        [SerializeField] private AudioSource footstepAudioSource;

        [Header("Movement")]
        [SerializeField] private float dashSpeed = 4f;
        [SerializeField] private float dashDuration = 0.2f;
        [SerializeField] private float dashCooldown = 1f;

        [Header("Audio")]
        [SerializeField] private float footstepInterval = 0.5f;

        private Vector2 moveInput;
        private bool isDashing;
        private float dashTimer;
        private float dashCooldownTimer;
        private Vector3 dashDirection;
        private float footstepTimer;
        private bool isMoving;

        public bool IsDashing => isDashing;

        private void Start()
        {
            ApplyConfigSettings();

            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }

            if (characterController == null)
            {
                characterController = GetComponent<CharacterController>();
            }

            gameObject.layer = LayerMask.NameToLayer("Human");
        }

        private void ApplyConfigSettings()
        {
            if (MatchManager.Instance?.Config == null) return;

            var config = MatchManager.Instance.Config;
            dashSpeed = config.humanDashSpeed;
            dashDuration = config.humanDashDuration;
            dashCooldown = config.humanDashCooldown;
            footstepInterval = config.humanFootstepInterval;
        }

        private void Update()
        {
            HandleDashCooldown();
            HandleFootsteps();

            if (isDashing)
            {
                HandleDash();
            }
        }

        public void OnMove(InputValue value)
        {
            moveInput = value.Get<Vector2>();
            isMoving = moveInput.magnitude > 0.1f;
        }

        public void OnDash(InputValue value)
        {
            if (value.isPressed && !isDashing && dashCooldownTimer <= 0)
            {
                StartDash();
            }
        }

        public void OnSwing(InputValue value)
        {
            if (value.isPressed && swatterTool != null)
            {
                swatterTool.Swing();
            }
        }

        public void OnSpray(InputValue value)
        {
            if (sprayTool != null)
            {
                if (value.isPressed)
                {
                    sprayTool.StartSpraying();
                }
                else
                {
                    sprayTool.StopSpraying();
                }
            }
        }

        private void StartDash()
        {
            isDashing = true;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown;

            if (cameraTransform != null)
            {
                Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
                Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
                dashDirection = (forward * moveInput.y + right * moveInput.x).normalized;
            }
            else
            {
                dashDirection = transform.forward;
            }

            if (dashDirection.magnitude < 0.1f)
            {
                dashDirection = transform.forward;
            }

            Debug.Log("[HumanController] Dash started!");
        }

        private void HandleDash()
        {
            if (characterController != null)
            {
                characterController.Move(dashDirection * dashSpeed * Time.deltaTime);
            }

            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0)
            {
                isDashing = false;
                Debug.Log("[HumanController] Dash ended");
            }
        }

        private void HandleDashCooldown()
        {
            if (dashCooldownTimer > 0)
            {
                dashCooldownTimer -= Time.deltaTime;
            }
        }

        private void HandleFootsteps()
        {
            if (!isMoving || footstepAudioSource == null) return;

            footstepTimer += Time.deltaTime;
            if (footstepTimer >= footstepInterval)
            {
                footstepTimer = 0f;
                footstepAudioSource.Play();
            }
        }

        public float GetDashCooldownPercent()
        {
            return dashCooldownTimer / dashCooldown;
        }

        public void SetSwatterTool(SwatterTool tool)
        {
            swatterTool = tool;
        }

        public void SetSprayTool(SprayTool tool)
        {
            sprayTool = tool;
        }
    }
}
