using UnityEngine;

namespace DSM.Gameplay
{
    [RequireComponent(typeof(Health))]
    public class Damageable : MonoBehaviour
    {
        private Health health;

        public Health Health => health;

        private void Awake()
        {
            health = GetComponent<Health>();
        }

        public void TakeDamage(float amount, GameObject source = null)
        {
            if (health == null) return;

            health.TakeDamage(amount);

            if (source != null)
            {
                Debug.Log($"[Damageable] {gameObject.name} took {amount} damage from {source.name}");
            }
        }

        public void Heal(float amount)
        {
            if (health == null) return;
            health.Heal(amount);
        }
    }
}
