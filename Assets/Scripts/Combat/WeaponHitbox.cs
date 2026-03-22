using System.Collections.Generic;
using UnityEngine;

namespace InTheCage.ActionPrototype.Combat
{
    public class WeaponHitbox : MonoBehaviour
    {
        [SerializeField] private Collider hitCollider;
        [SerializeField] private Transform ownerRoot;

        private readonly HashSet<IDamageable> _hitTargets = new HashSet<IDamageable>();
        private AttackData _activeAttackData;
        private GameObject _instigator;
        private bool _isActive;

        private void Reset()
        {
            hitCollider = GetComponent<Collider>();
            ownerRoot = transform.root;
        }

        private void Awake()
        {
            if (hitCollider != null)
            {
                hitCollider.isTrigger = true;
                hitCollider.enabled = false;
            }
        }

        public void BeginAttack(AttackData attackData, GameObject instigator)
        {
            _activeAttackData = attackData;
            _instigator = instigator;
            _hitTargets.Clear();
            _isActive = attackData != null;

            if (hitCollider != null)
            {
                hitCollider.enabled = _isActive;
            }
        }

        public void EndAttack()
        {
            _activeAttackData = null;
            _instigator = null;
            _isActive = false;
            _hitTargets.Clear();

            if (hitCollider != null)
            {
                hitCollider.enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isActive || _activeAttackData == null)
            {
                return;
            }

            if (ownerRoot != null && other.transform.root == ownerRoot)
            {
                return;
            }

            IDamageable damageable = other.GetComponentInParent<IDamageable>();
            if (damageable == null || !damageable.IsAlive || _hitTargets.Contains(damageable))
            {
                return;
            }

            _hitTargets.Add(damageable);

            Vector3 hitPoint = other.ClosestPoint(transform.position);
            Vector3 hitNormal = (other.transform.position - transform.position).normalized;
            if (hitNormal.sqrMagnitude <= 0.0001f)
            {
                hitNormal = transform.forward;
            }

            DamageInfo damageInfo = new DamageInfo
            {
                Instigator = _instigator,
                Damage = _activeAttackData.Damage,
                HitPoint = hitPoint,
                HitNormal = hitNormal,
                HitStopDuration = _activeAttackData.HitStopDuration,
                StaggerDuration = _activeAttackData.StaggerDuration,
                Knockback = transform.TransformDirection(_activeAttackData.Knockback)
            };

            damageable.ReceiveDamage(damageInfo);
        }
    }
}

