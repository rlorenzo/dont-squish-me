using UnityEngine;
using DSM.Core;

namespace DSM.Gameplay
{
    [RequireComponent(typeof(Collider))]
    public class CollectibleCrumb : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 90f;
        [SerializeField] private float bobHeight = 0.01f;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private AudioSource collectSound;
        [SerializeField] private ParticleSystem collectEffect;

        private Vector3 startPosition;
        private bool isCollected;
        private LayerMask flyLayer;

        private void Start()
        {
            startPosition = transform.position;
            flyLayer = LayerMask.GetMask("Fly");
            gameObject.layer = LayerMask.NameToLayer("Interactables");
            gameObject.tag = "Crumb";

            var collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.isTrigger = true;
            }
        }

        private void Update()
        {
            if (isCollected) return;

            // Rotate
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

            // Bob up and down
            float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (isCollected) return;

            // Check if it's a fly
            if (((1 << other.gameObject.layer) & flyLayer) != 0)
            {
                Collect();
            }
        }

        private void Collect()
        {
            isCollected = true;

            // Play effects
            if (collectSound != null)
            {
                collectSound.Play();
            }

            if (collectEffect != null)
            {
                collectEffect.Play();
            }

            // Notify match manager
            if (MatchManager.Instance != null)
            {
                MatchManager.Instance.CollectCrumb();
            }

            Debug.Log("[CollectibleCrumb] Crumb collected!");

            // Hide the crumb
            GetComponent<Renderer>()?.gameObject.SetActive(false);

            // Destroy after effects finish
            Destroy(gameObject, 2f);
        }

        public void Reset()
        {
            isCollected = false;
            transform.position = startPosition;
            GetComponent<Renderer>()?.gameObject.SetActive(true);
        }
    }
}
