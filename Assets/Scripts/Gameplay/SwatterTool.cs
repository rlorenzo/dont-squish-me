using UnityEngine;
using DSM.Core;

namespace DSM.Gameplay
{
    [RequireComponent(typeof(Rigidbody))]
    public class SwatterTool : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float damage = 60f;
        [SerializeField] private float swingCooldown = 0.5f;
        [SerializeField] private float swingForce = 10f;
        [SerializeField] private float hitRadius = 0.15f;
        [SerializeField] private LayerMask flyLayer;

        [Header("References")]
        [SerializeField] private Transform swatterHead;
        [SerializeField] private AudioSource swingAudioSource;
        [SerializeField] private AudioSource hitAudioSource;
        [SerializeField] private ParticleSystem hitEffect;

        [Header("Physics Swing")]
        [SerializeField] private bool usePhysicsSwing = true;
        [SerializeField] private float swingTorque = 500f;
        [SerializeField] private float swingDuration = 0.3f;

        private Rigidbody rb;
        private float cooldownTimer;
        private bool isSwinging;
        private float swingTimer;
        private Vector3 previousPosition;
        private float currentSwingVelocity;

        public bool CanSwing => cooldownTimer <= 0 && !isSwinging;
        public float SwingVelocity => currentSwingVelocity;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();

            if (swatterHead == null)
            {
                swatterHead = transform;
            }

            if (flyLayer == 0)
            {
                flyLayer = LayerMask.GetMask("Fly");
            }
        }

        private void Start()
        {
            ApplyConfigSettings();
            previousPosition = swatterHead.position;
            gameObject.layer = LayerMask.NameToLayer("Tools");
        }

        private void ApplyConfigSettings()
        {
            if (MatchManager.Instance?.Config == null) return;

            var config = MatchManager.Instance.Config;
            damage = config.swatterDamage;
            swingCooldown = config.swatterCooldown;
            swingForce = config.swatterSwingForce;
            hitRadius = config.swatterHitRadius;
        }

        private void Update()
        {
            if (cooldownTimer > 0)
            {
                cooldownTimer -= Time.deltaTime;
            }

            // Calculate swing velocity for VR tracking
            currentSwingVelocity = (swatterHead.position - previousPosition).magnitude / Time.deltaTime;
            previousPosition = swatterHead.position;

            if (isSwinging)
            {
                HandleSwingAnimation();
            }
        }

        private void FixedUpdate()
        {
            // Check for collision during swing
            if (isSwinging || currentSwingVelocity > 1f)
            {
                CheckForFlyHit();
            }
        }

        public void Swing()
        {
            if (!CanSwing) return;

            isSwinging = true;
            swingTimer = swingDuration;
            cooldownTimer = swingCooldown;

            if (usePhysicsSwing && rb != null)
            {
                rb.AddTorque(transform.right * swingTorque, ForceMode.Impulse);
            }

            if (swingAudioSource != null)
            {
                swingAudioSource.Play();
            }

            Debug.Log("[SwatterTool] Swing!");
        }

        private void HandleSwingAnimation()
        {
            swingTimer -= Time.deltaTime;
            if (swingTimer <= 0)
            {
                isSwinging = false;
            }
        }

        private void CheckForFlyHit()
        {
            Collider[] hits = Physics.OverlapSphere(swatterHead.position, hitRadius, flyLayer);

            foreach (var hit in hits)
            {
                var damageable = hit.GetComponent<Damageable>();
                if (damageable != null)
                {
                    OnFlyHit(damageable, hit.transform.position);
                    break; // Only hit one fly per swing
                }
            }
        }

        private void OnFlyHit(Damageable target, Vector3 hitPosition)
        {
            // Apply damage based on swing velocity
            float velocityMultiplier = Mathf.Clamp(currentSwingVelocity / 5f, 0.5f, 2f);
            float finalDamage = damage * velocityMultiplier;

            target.TakeDamage(finalDamage, gameObject);

            // Play hit effects
            if (hitAudioSource != null)
            {
                hitAudioSource.Play();
            }

            if (hitEffect != null)
            {
                hitEffect.transform.position = hitPosition;
                hitEffect.Play();
            }

            // Apply knockback force to fly
            var flyRb = target.GetComponent<Rigidbody>();
            if (flyRb != null)
            {
                Vector3 knockbackDirection = (target.transform.position - swatterHead.position).normalized;
                flyRb.AddForce(knockbackDirection * swingForce, ForceMode.Impulse);
            }

            Debug.Log($"[SwatterTool] Hit fly for {finalDamage} damage!");
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isSwinging && currentSwingVelocity < 1f) return;

            if (((1 << other.gameObject.layer) & flyLayer) != 0)
            {
                var damageable = other.GetComponent<Damageable>();
                if (damageable != null)
                {
                    OnFlyHit(damageable, other.transform.position);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (swatterHead != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(swatterHead.position, hitRadius);
            }
        }

        public float GetCooldownPercent()
        {
            return cooldownTimer / swingCooldown;
        }
    }
}
