using InTheCage.Combat;
using UnityEngine;

namespace InTheCage.AI
{
    public class SimplePracticeAI : MonoBehaviour
    {
        [SerializeField] private FighterCombatStateMachine combatStateMachine;
        [SerializeField] private Transform selfTransform;
        [SerializeField] private Transform targetTransform;

        [Header("Behavior")]
        [SerializeField] private float preferredDistance = 2f;
        [SerializeField] private float distanceTolerance = 0.75f;
        [SerializeField] private float thinkInterval = 0.35f;
        [SerializeField] private float attackChance = 0.65f;
        [SerializeField] private float grabChance = 0.25f;
        [SerializeField] private float defenseChance = 0.4f;

        private float _nextThinkTime;

        private void Reset()
        {
            combatStateMachine = GetComponent<FighterCombatStateMachine>();
            selfTransform = transform;
        }

        private void Update()
        {
            if (combatStateMachine == null || selfTransform == null || targetTransform == null)
            {
                return;
            }

            Vector3 toTarget = targetTransform.position - selfTransform.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude > 0.001f)
            {
                combatStateMachine.SetAimDirection(toTarget.normalized);
            }

            Vector2 moveInput = CalculateMoveInput(toTarget);
            combatStateMachine.SetMoveInput(moveInput);

            if (Time.time < _nextThinkTime)
            {
                return;
            }

            _nextThinkTime = Time.time + thinkInterval;
            ThinkAction();
        }

        private Vector2 CalculateMoveInput(Vector3 toTarget)
        {
            float distance = toTarget.magnitude;
            Vector3 dir = toTarget.normalized;

            if (distance > preferredDistance + distanceTolerance)
            {
                return new Vector2(dir.x, dir.z);
            }

            if (distance < preferredDistance - distanceTolerance)
            {
                return new Vector2(-dir.x, -dir.z);
            }

            return Vector2.zero;
        }

        private void ThinkAction()
        {
            if (Random.value < defenseChance && combatStateMachine.CurrentMode != CombatMode.Defense)
            {
                combatStateMachine.ToggleMode();
                return;
            }

            if (combatStateMachine.CurrentMode == CombatMode.Defense && Random.value < 0.4f)
            {
                combatStateMachine.ToggleMode();
            }

            if (Random.value > attackChance)
            {
                return;
            }

            if (Random.value < grabChance)
            {
                combatStateMachine.RequestGrab();
            }
            else
            {
                combatStateMachine.RequestStrike();
            }

            if (Random.value < 0.2f)
            {
                combatStateMachine.RequestDash();
            }
        }
    }
}

