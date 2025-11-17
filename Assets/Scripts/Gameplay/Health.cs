using UnityEngine;
using System;
using DSM.Core;

namespace DSM.Gameplay
{
    public class Health : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float currentHealth;
        [SerializeField] private bool isInvulnerable;

        public float MaxHealth => maxHealth;
        public float CurrentHealth => currentHealth;
        public float HealthPercent => currentHealth / maxHealth;
        public bool IsInvulnerable { get => isInvulnerable; set => isInvulnerable = value; }
        public bool IsDead => currentHealth <= 0;

        public event Action<float> OnHealthChanged;
        public event Action OnDeath;

        private void Start()
        {
            if (MatchManager.Instance?.Config != null &&
                GetComponent<FlyController>() != null)
            {
                maxHealth = MatchManager.Instance.Config.flyMaxHealth;
            }

            currentHealth = maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (isInvulnerable || IsDead) return;

            currentHealth -= amount;
            currentHealth = Mathf.Max(0, currentHealth);

            OnHealthChanged?.Invoke(HealthPercent);
            GameEvents.RaiseFlyHealthChanged(HealthPercent);

            Debug.Log($"[Health] Took {amount} damage. Health: {currentHealth}/{maxHealth}");

            if (currentHealth <= 0)
            {
                Die();
            }
        }

        public void Heal(float amount)
        {
            if (IsDead) return;

            currentHealth += amount;
            currentHealth = Mathf.Min(currentHealth, maxHealth);

            OnHealthChanged?.Invoke(HealthPercent);
            GameEvents.RaiseFlyHealthChanged(HealthPercent);

            Debug.Log($"[Health] Healed {amount}. Health: {currentHealth}/{maxHealth}");
        }

        public void SetHealth(float amount)
        {
            currentHealth = Mathf.Clamp(amount, 0, maxHealth);
            OnHealthChanged?.Invoke(HealthPercent);
            GameEvents.RaiseFlyHealthChanged(HealthPercent);
        }

        public void ResetHealth()
        {
            currentHealth = maxHealth;
            OnHealthChanged?.Invoke(HealthPercent);
            GameEvents.RaiseFlyHealthChanged(HealthPercent);
        }

        private void Die()
        {
            Debug.Log("[Health] Died!");
            OnDeath?.Invoke();
            GameEvents.RaiseFlyDied();
        }

        public void SetInvulnerable(bool invulnerable)
        {
            isInvulnerable = invulnerable;
            Debug.Log($"[Health] Invulnerability set to: {invulnerable}");
        }
    }
}
