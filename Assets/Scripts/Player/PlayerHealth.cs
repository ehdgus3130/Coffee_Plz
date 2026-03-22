using System;
using InTheCage.ActionPrototype.Combat;
using UnityEngine;

namespace InTheCage.ActionPrototype.Player
{
    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private PlayerStateMachine stateMachine;
        [SerializeField] private float maxHealth = 100f;

        public Transform Transform => transform;
        public bool IsAlive => CurrentHealth > 0f;
        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }

        public event Action<float, float> OnHealthChanged;
        public event Action OnDied;

        private void Awake()
        {
            CurrentHealth = maxHealth;
        }

        private void Reset()
        {
            stateMachine = GetComponent<PlayerStateMachine>();
        }

        public void ReceiveDamage(DamageInfo damageInfo)
        {
            if (!IsAlive)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0f, CurrentHealth - damageInfo.Damage);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            if (CurrentHealth <= 0f)
            {
                stateMachine?.SetState(PlayerStateType.Dead);
                OnDied?.Invoke();
                return;
            }

            stateMachine?.SetState(PlayerStateType.Hit);
        }

        public void RestoreFullHealth()
        {
            CurrentHealth = maxHealth;
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
        }
    }
}

