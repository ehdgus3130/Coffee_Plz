using UnityEngine;

namespace InTheCage.ActionPrototype.Combat
{
    public interface IDamageable
    {
        Transform Transform { get; }
        bool IsAlive { get; }
        void ReceiveDamage(DamageInfo damageInfo);
    }
}

