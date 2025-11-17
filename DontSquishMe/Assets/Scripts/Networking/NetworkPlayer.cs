using UnityEngine;
using Unity.Netcode;
using DSM.Core;
using DSM.Gameplay;

namespace DSM.Networking
{
    public class NetworkPlayer : NetworkBehaviour
    {
        [Header("Sync Settings")]
        [SerializeField] private float positionSyncRate = 0.05f;
        [SerializeField] private float rotationSyncRate = 0.05f;
        [SerializeField] private float interpolationSpeed = 15f;

        [Header("References")]
        [SerializeField] private Transform headTransform;
        [SerializeField] private Transform leftHandTransform;
        [SerializeField] private Transform rightHandTransform;

        // Networked variables
        private NetworkVariable<Vector3> networkPosition = new NetworkVariable<Vector3>();
        private NetworkVariable<Quaternion> networkRotation = new NetworkVariable<Quaternion>();
        private NetworkVariable<Vector3> networkHeadPosition = new NetworkVariable<Vector3>();
        private NetworkVariable<Quaternion> networkHeadRotation = new NetworkVariable<Quaternion>();
        private NetworkVariable<Vector3> networkLeftHandPosition = new NetworkVariable<Vector3>();
        private NetworkVariable<Quaternion> networkLeftHandRotation = new NetworkVariable<Quaternion>();
        private NetworkVariable<Vector3> networkRightHandPosition = new NetworkVariable<Vector3>();
        private NetworkVariable<Quaternion> networkRightHandRotation = new NetworkVariable<Quaternion>();
        private NetworkVariable<float> networkHealth = new NetworkVariable<float>();
        private NetworkVariable<PlayerRole> networkRole = new NetworkVariable<PlayerRole>();

        private float positionSyncTimer;
        private float rotationSyncTimer;

        private Health health;

        public PlayerRole Role => networkRole.Value;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            health = GetComponent<Health>();

            if (IsOwner)
            {
                // Set the role from RoleManager
                if (RoleManager.Instance != null)
                {
                    SetRoleServerRpc(RoleManager.Instance.LocalPlayerRole);
                }

                if (health != null)
                {
                    health.OnHealthChanged += OnLocalHealthChanged;
                }
            }
            else
            {
                // Disable local components for non-owned players
                DisableLocalComponents();
            }

            networkHealth.OnValueChanged += OnNetworkHealthChanged;
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();

            if (health != null && IsOwner)
            {
                health.OnHealthChanged -= OnLocalHealthChanged;
            }

            networkHealth.OnValueChanged -= OnNetworkHealthChanged;
        }

        private void Update()
        {
            if (IsOwner)
            {
                SyncTransformsToNetwork();
            }
            else
            {
                InterpolateFromNetwork();
            }
        }

        private void SyncTransformsToNetwork()
        {
            positionSyncTimer += Time.deltaTime;
            rotationSyncTimer += Time.deltaTime;

            if (positionSyncTimer >= positionSyncRate)
            {
                positionSyncTimer = 0;
                UpdatePositionServerRpc(transform.position);

                if (headTransform != null)
                {
                    UpdateHeadPositionServerRpc(headTransform.position, headTransform.rotation);
                }

                if (leftHandTransform != null)
                {
                    UpdateLeftHandServerRpc(leftHandTransform.position, leftHandTransform.rotation);
                }

                if (rightHandTransform != null)
                {
                    UpdateRightHandServerRpc(rightHandTransform.position, rightHandTransform.rotation);
                }
            }

            if (rotationSyncTimer >= rotationSyncRate)
            {
                rotationSyncTimer = 0;
                UpdateRotationServerRpc(transform.rotation);
            }
        }

        private void InterpolateFromNetwork()
        {
            // Interpolate body
            transform.position = Vector3.Lerp(transform.position, networkPosition.Value, Time.deltaTime * interpolationSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, networkRotation.Value, Time.deltaTime * interpolationSpeed);

            // Interpolate head
            if (headTransform != null)
            {
                headTransform.position = Vector3.Lerp(headTransform.position, networkHeadPosition.Value, Time.deltaTime * interpolationSpeed);
                headTransform.rotation = Quaternion.Slerp(headTransform.rotation, networkHeadRotation.Value, Time.deltaTime * interpolationSpeed);
            }

            // Interpolate hands
            if (leftHandTransform != null)
            {
                leftHandTransform.position = Vector3.Lerp(leftHandTransform.position, networkLeftHandPosition.Value, Time.deltaTime * interpolationSpeed);
                leftHandTransform.rotation = Quaternion.Slerp(leftHandTransform.rotation, networkLeftHandRotation.Value, Time.deltaTime * interpolationSpeed);
            }

            if (rightHandTransform != null)
            {
                rightHandTransform.position = Vector3.Lerp(rightHandTransform.position, networkRightHandPosition.Value, Time.deltaTime * interpolationSpeed);
                rightHandTransform.rotation = Quaternion.Slerp(rightHandTransform.rotation, networkRightHandRotation.Value, Time.deltaTime * interpolationSpeed);
            }
        }

        private void DisableLocalComponents()
        {
            // Disable input and camera for non-owned players
            var controllers = GetComponentsInChildren<MonoBehaviour>();
            foreach (var controller in controllers)
            {
                if (controller is FlyController || controller is HumanController)
                {
                    controller.enabled = false;
                }
            }

            var cameras = GetComponentsInChildren<Camera>();
            foreach (var cam in cameras)
            {
                cam.enabled = false;
            }

            var audioListeners = GetComponentsInChildren<AudioListener>();
            foreach (var listener in audioListeners)
            {
                listener.enabled = false;
            }
        }

        private void OnLocalHealthChanged(float healthPercent)
        {
            if (IsOwner)
            {
                UpdateHealthServerRpc(healthPercent);
            }
        }

        private void OnNetworkHealthChanged(float previousValue, float newValue)
        {
            if (!IsOwner && health != null)
            {
                health.SetHealth(newValue * health.MaxHealth);
            }
        }

        [ServerRpc]
        private void UpdatePositionServerRpc(Vector3 position)
        {
            networkPosition.Value = position;
        }

        [ServerRpc]
        private void UpdateRotationServerRpc(Quaternion rotation)
        {
            networkRotation.Value = rotation;
        }

        [ServerRpc]
        private void UpdateHeadPositionServerRpc(Vector3 position, Quaternion rotation)
        {
            networkHeadPosition.Value = position;
            networkHeadRotation.Value = rotation;
        }

        [ServerRpc]
        private void UpdateLeftHandServerRpc(Vector3 position, Quaternion rotation)
        {
            networkLeftHandPosition.Value = position;
            networkLeftHandRotation.Value = rotation;
        }

        [ServerRpc]
        private void UpdateRightHandServerRpc(Vector3 position, Quaternion rotation)
        {
            networkRightHandPosition.Value = position;
            networkRightHandRotation.Value = rotation;
        }

        [ServerRpc]
        private void UpdateHealthServerRpc(float healthPercent)
        {
            networkHealth.Value = healthPercent;
        }

        [ServerRpc]
        private void SetRoleServerRpc(PlayerRole role)
        {
            networkRole.Value = role;
        }

        public void SetTransformReferences(Transform head, Transform leftHand, Transform rightHand)
        {
            headTransform = head;
            leftHandTransform = leftHand;
            rightHandTransform = rightHand;
        }
    }
}
