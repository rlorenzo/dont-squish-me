using UnityEngine;
using UnityEngine.InputSystem;
using DSM.Core;

namespace DSM.XR
{
    public class DesktopCameraController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float sprintMultiplier = 2f;
        [SerializeField] private float flyModeSpeedMultiplier = 0.5f;

        [Header("Look")]
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float maxLookAngle = 89f;

        [Header("References")]
        [SerializeField] private Camera mainCamera;

        private Vector2 moveInput;
        private Vector2 lookInput;
        private bool isSprinting;
        private float rotationX;
        private float rotationY;
        private bool cursorLocked;
        private PlayerRole currentRole = PlayerRole.Human;

        private void Start()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            LockCursor();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ToggleCursorLock();
            }

            if (cursorLocked)
            {
                HandleLook();
                HandleMovement();
            }
        }

        private void HandleLook()
        {
            lookInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

            rotationY += lookInput.x * mouseSensitivity;
            rotationX -= lookInput.y * mouseSensitivity;
            rotationX = Mathf.Clamp(rotationX, -maxLookAngle, maxLookAngle);

            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
        }

        private void HandleMovement()
        {
            moveInput = Vector2.zero;

            if (Input.GetKey(KeyCode.W)) moveInput.y += 1;
            if (Input.GetKey(KeyCode.S)) moveInput.y -= 1;
            if (Input.GetKey(KeyCode.A)) moveInput.x -= 1;
            if (Input.GetKey(KeyCode.D)) moveInput.x += 1;

            isSprinting = Input.GetKey(KeyCode.LeftShift);

            float currentSpeed = moveSpeed;
            if (isSprinting) currentSpeed *= sprintMultiplier;
            if (currentRole == PlayerRole.Fly) currentSpeed *= flyModeSpeedMultiplier;

            Vector3 moveDirection = transform.right * moveInput.x + transform.forward * moveInput.y;

            if (currentRole == PlayerRole.Human)
            {
                moveDirection.y = 0;
            }

            transform.position += moveDirection.normalized * currentSpeed * Time.deltaTime;
        }

        public void SetRole(PlayerRole role)
        {
            currentRole = role;
            if (role == PlayerRole.Fly)
            {
                transform.localScale = Vector3.one * 0.02f;
            }
            else
            {
                transform.localScale = Vector3.one;
            }
        }

        private void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            cursorLocked = true;
        }

        private void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            cursorLocked = false;
        }

        private void ToggleCursorLock()
        {
            if (cursorLocked)
            {
                UnlockCursor();
            }
            else
            {
                LockCursor();
            }
        }
    }
}
