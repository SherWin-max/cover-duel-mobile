using System;
using UnityEngine;

namespace CoverDuel.Combat
{
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField] private CombatStateController stateController;

        public int CurrentHealth { get; private set; }
        public int MaxHealth => maxHealth;
        public bool IsDead => CurrentHealth <= 0;

        public event Action<int, int> HealthChanged;
        public event Action Died;

        private void Awake()
        {
            CurrentHealth = maxHealth;

            if (stateController == null)
            {
                stateController = GetComponent<CombatStateController>();
            }
        }

        public void TakeDamage(int amount)
        {
            if (IsDead)
            {
                return;
            }

            if (amount <= 0)
            {
                Debug.LogWarning($"Ignored invalid damage amount: {amount}", this);
                return;
            }

            CurrentHealth = Mathf.Max(CurrentHealth - amount, 0);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth == 0)
            {
                stateController?.TryChangeState(CombatState.Dead);
                Died?.Invoke();
            }
        }

        public void ResetHealth()
        {
            CurrentHealth = maxHealth;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            maxHealth = Mathf.Max(1, maxHealth);
        }
#endif
    }
}
