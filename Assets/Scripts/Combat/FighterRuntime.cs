using System;
using UnityEngine;

namespace InTheCage.Combat
{
    public class FighterRuntime : MonoBehaviour
    {
        [Header("Base Stats")]
        [SerializeField] private int maxHp = 100;
        [SerializeField] private int currentHp = 100;
        [SerializeField] private int currentExperience;
        [SerializeField] private int minimumExperienceFloor;

        public int MaxHp => maxHp;
        public int CurrentHp => currentHp;
        public int CurrentExperience => currentExperience;
        public bool IsDead => currentHp <= 0;

        public event Action<int, int> OnHpChanged;
        public event Action<int> OnExperienceChanged;
        public event Action OnDefeated;

        public void ResetForRound()
        {
            currentHp = maxHp;
            OnHpChanged?.Invoke(currentHp, maxHp);
        }

        public void ApplyDamage(int amount)
        {
            if (amount <= 0 || IsDead)
            {
                return;
            }

            currentHp = Mathf.Max(0, currentHp - amount);
            OnHpChanged?.Invoke(currentHp, maxHp);

            if (currentHp == 0)
            {
                OnDefeated?.Invoke();
            }
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            currentExperience += amount;
            OnExperienceChanged?.Invoke(currentExperience);
        }

        public void ApplyDefeatPenalty(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            currentExperience = Mathf.Max(minimumExperienceFloor, currentExperience - amount);
            OnExperienceChanged?.Invoke(currentExperience);
        }
    }
}

