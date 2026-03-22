using UnityEngine;

namespace InTheCage.ActionPrototype.Combat
{
    public class Hurtbox : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour damageableSource;

        public IDamageable Damageable { get; private set; }

        private void Awake()
        {
            Damageable = damageableSource as IDamageable;
        }

        private void Reset()
        {
            damageableSource = GetComponentInParent<MonoBehaviour>();
        }
    }
}

