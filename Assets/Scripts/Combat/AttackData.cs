using UnityEngine;

namespace InTheCage.ActionPrototype.Combat
{
    [CreateAssetMenu(menuName = "InTheCage/Combat/Attack Data", fileName = "AttackData")]
    public class AttackData : ScriptableObject
    {
        [SerializeField] private string attackId = "light_01";
        [SerializeField] private float damage = 10f;
        [SerializeField] private float range = 2f;
        [SerializeField] private float radius = 0.6f;
        [SerializeField] private float staminaCost;
        [SerializeField] private float hitStopDuration = 0.05f;
        [SerializeField] private float staggerDuration = 0.15f;
        [SerializeField] private Vector3 knockback = new Vector3(0f, 0f, 1f);

        public string AttackId => attackId;
        public float Damage => damage;
        public float Range => range;
        public float Radius => radius;
        public float StaminaCost => staminaCost;
        public float HitStopDuration => hitStopDuration;
        public float StaggerDuration => staggerDuration;
        public Vector3 Knockback => knockback;
    }
}

