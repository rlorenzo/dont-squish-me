using UnityEngine;
using System.Collections.Generic;
using DSM.Core;

namespace DSM.Gameplay
{
    public class SprayTool : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float damagePerSecond = 25f;
        [SerializeField] private float slowMultiplier = 0.5f;
        [SerializeField] private float maxPressure = 100f;
        [SerializeField] private float drainRate = 20f;
        [SerializeField] private float rechargeRate = 10f;
        [SerializeField] private float coneAngle = 30f;
        [SerializeField] private float range = 2f;
        [SerializeField] private LayerMask flyLayer;

        [Header("References")]
        [SerializeField] private Transform sprayNozzle;
        [SerializeField] private ParticleSystem sprayParticles;
        [SerializeField] private AudioSource sprayAudioSource;
        [SerializeField] private Light sprayLight;

        private float currentPressure;
        private bool isSpraying;
        private HashSet<Damageable> affectedTargets = new HashSet<Damageable>();
        private float damageTickTimer;
        private const float DAMAGE_TICK_INTERVAL = 0.1f;

        public float CurrentPressure => currentPressure;
        public float MaxPressure => maxPressure;
        public float PressurePercent => currentPressure / maxPressure;
        public bool IsSpraying => isSpraying;

        private void Awake()
        {
            if (sprayNozzle == null)
            {
                sprayNozzle = transform;
            }

            if (flyLayer == 0)
            {
                flyLayer = LayerMask.GetMask("Fly");
            }
        }

        private void Start()
        {
            ApplyConfigSettings();
            currentPressure = maxPressure;
            gameObject.layer = LayerMask.NameToLayer("Tools");
        }

        private void ApplyConfigSettings()
        {
            if (MatchManager.Instance?.Config == null) return;

            var config = MatchManager.Instance.Config;
            damagePerSecond = config.sprayDamagePerSecond;
            slowMultiplier = config.spraySlowMultiplier;
            maxPressure = config.sprayMaxPressure;
            drainRate = config.sprayDrainRate;
            rechargeRate = config.sprayRechargeRate;
            coneAngle = config.sprayConeAngle;
            range = config.sprayRange;
            currentPressure = maxPressure;
        }

        private void Update()
        {
            if (isSpraying)
            {
                HandleSpraying();
            }
            else
            {
                HandleRecharge();
            }
        }

        public void StartSpraying()
        {
            if (currentPressure <= 0) return;

            isSpraying = true;

            if (sprayParticles != null)
            {
                sprayParticles.Play();
            }

            if (sprayAudioSource != null)
            {
                sprayAudioSource.Play();
            }

            if (sprayLight != null)
            {
                sprayLight.enabled = true;
            }

            Debug.Log("[SprayTool] Started spraying");
        }

        public void StopSpraying()
        {
            isSpraying = false;

            if (sprayParticles != null)
            {
                sprayParticles.Stop();
            }

            if (sprayAudioSource != null)
            {
                sprayAudioSource.Stop();
            }

            if (sprayLight != null)
            {
                sprayLight.enabled = false;
            }

            // Remove slow effect from all affected targets
            foreach (var target in affectedTargets)
            {
                if (target != null)
                {
                    var flyController = target.GetComponent<FlyController>();
                    if (flyController != null)
                    {
                        flyController.RemoveSlow();
                    }
                }
            }

            affectedTargets.Clear();
            Debug.Log("[SprayTool] Stopped spraying");
        }

        private void HandleSpraying()
        {
            // Drain pressure
            currentPressure -= drainRate * Time.deltaTime;

            if (currentPressure <= 0)
            {
                currentPressure = 0;
                StopSpraying();
                return;
            }

            // Check for flies in cone
            CheckForFliesInCone();

            // Apply damage over time
            damageTickTimer += Time.deltaTime;
            if (damageTickTimer >= DAMAGE_TICK_INTERVAL)
            {
                damageTickTimer = 0;
                ApplyDamageToTargets();
            }
        }

        private void HandleRecharge()
        {
            if (currentPressure < maxPressure)
            {
                currentPressure += rechargeRate * Time.deltaTime;
                currentPressure = Mathf.Min(currentPressure, maxPressure);
            }
        }

        private void CheckForFliesInCone()
        {
            // Find all potential targets in range
            Collider[] potentialTargets = Physics.OverlapSphere(sprayNozzle.position, range, flyLayer);

            HashSet<Damageable> currentFrameTargets = new HashSet<Damageable>();

            foreach (var collider in potentialTargets)
            {
                Vector3 directionToTarget = (collider.transform.position - sprayNozzle.position).normalized;
                float angle = Vector3.Angle(sprayNozzle.forward, directionToTarget);

                if (angle <= coneAngle)
                {
                    // Target is within spray cone
                    var damageable = collider.GetComponent<Damageable>();
                    if (damageable != null)
                    {
                        currentFrameTargets.Add(damageable);

                        // Apply slow effect if not already affected
                        if (!affectedTargets.Contains(damageable))
                        {
                            var flyController = collider.GetComponent<FlyController>();
                            if (flyController != null)
                            {
                                flyController.ApplySlow(slowMultiplier);
                            }
                        }
                    }
                }
            }

            // Remove slow from targets no longer in cone
            foreach (var target in affectedTargets)
            {
                if (target != null && !currentFrameTargets.Contains(target))
                {
                    var flyController = target.GetComponent<FlyController>();
                    if (flyController != null)
                    {
                        flyController.RemoveSlow();
                    }
                }
            }

            affectedTargets = currentFrameTargets;
        }

        private void ApplyDamageToTargets()
        {
            float tickDamage = damagePerSecond * DAMAGE_TICK_INTERVAL;

            foreach (var target in affectedTargets)
            {
                if (target != null)
                {
                    target.TakeDamage(tickDamage, gameObject);
                }
            }
        }

        public void RefillPressure()
        {
            currentPressure = maxPressure;
            Debug.Log("[SprayTool] Pressure refilled");
        }

        private void OnDrawGizmosSelected()
        {
            if (sprayNozzle == null) return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(sprayNozzle.position, range);

            // Draw cone
            Vector3 forward = sprayNozzle.forward * range;
            Vector3 right = Quaternion.AngleAxis(coneAngle, sprayNozzle.up) * forward;
            Vector3 left = Quaternion.AngleAxis(-coneAngle, sprayNozzle.up) * forward;
            Vector3 up = Quaternion.AngleAxis(coneAngle, sprayNozzle.right) * forward;
            Vector3 down = Quaternion.AngleAxis(-coneAngle, sprayNozzle.right) * forward;

            Gizmos.DrawLine(sprayNozzle.position, sprayNozzle.position + right);
            Gizmos.DrawLine(sprayNozzle.position, sprayNozzle.position + left);
            Gizmos.DrawLine(sprayNozzle.position, sprayNozzle.position + up);
            Gizmos.DrawLine(sprayNozzle.position, sprayNozzle.position + down);
        }
    }
}
