using UnityEngine;

namespace InTheCage.Combat
{
    public class DirectionalCombatResolver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FighterCombatStateMachine attackerCombat;
        [SerializeField] private FighterRuntime attackerRuntime;
        [SerializeField] private FighterCombatStateMachine defenderCombat;
        [SerializeField] private FighterRuntime defenderRuntime;
        [SerializeField] private Transform attackerTransform;
        [SerializeField] private Transform defenderTransform;

        [Header("Damage")]
        [SerializeField] private int strikeDamage = 8;
        [SerializeField] private int grabDamage = 12;

        [Header("Direction Rules")]
        [SerializeField] private float blockAngleTolerance = 35f;
        [SerializeField] private float maxHitDistance = 2.5f;

        private void OnEnable()
        {
            if (attackerCombat == null)
            {
                return;
            }

            attackerCombat.OnStrikeRequested += ResolveStrike;
            attackerCombat.OnGrabRequested += ResolveGrab;
        }

        private void OnDisable()
        {
            if (attackerCombat == null)
            {
                return;
            }

            attackerCombat.OnStrikeRequested -= ResolveStrike;
            attackerCombat.OnGrabRequested -= ResolveGrab;
        }

        private void ResolveStrike()
        {
            ResolveAttack(strikeDamage, canBeBlocked: true);
        }

        private void ResolveGrab()
        {
            ResolveAttack(grabDamage, canBeBlocked: false);
        }

        private void ResolveAttack(int damage, bool canBeBlocked)
        {
            if (!IsSetupValid() || !IsWithinRange())
            {
                return;
            }

            bool blocked = canBeBlocked && IsDefenderBlockingDirection();
            defenderCombat.ResolveIncomingHit(blocked);

            if (!blocked)
            {
                defenderRuntime.ApplyDamage(damage);
            }
        }

        private bool IsSetupValid()
        {
            return attackerCombat != null
                && defenderCombat != null
                && attackerRuntime != null
                && defenderRuntime != null
                && attackerTransform != null
                && defenderTransform != null;
        }

        private bool IsWithinRange()
        {
            return Vector3.Distance(attackerTransform.position, defenderTransform.position) <= maxHitDistance;
        }

        private bool IsDefenderBlockingDirection()
        {
            if (defenderCombat.CurrentMode != CombatMode.Defense)
            {
                return false;
            }

            Vector3 attackDirection = attackerCombat.AimDirection;
            attackDirection.y = 0f;

            Vector3 defendDirection = defenderCombat.AimDirection;
            defendDirection.y = 0f;

            if (attackDirection.sqrMagnitude < 0.001f || defendDirection.sqrMagnitude < 0.001f)
            {
                return false;
            }

            float angle = Vector3.Angle(attackDirection.normalized, defendDirection.normalized);
            return angle <= blockAngleTolerance;
        }
    }
}

