using InTheCage.Combat;
using UnityEngine;

namespace InTheCage.Animation
{
    public class FighterAnimationBridge : MonoBehaviour
    {
        [SerializeField] private FighterCombatStateMachine combatStateMachine;
        [SerializeField] private Animator animator;

        [Header("Animator Params")]
        [SerializeField] private string moveSpeedParam = "MoveSpeed";
        [SerializeField] private string isDefenseModeParam = "IsDefenseMode";
        [SerializeField] private string strikeTriggerParam = "Strike";
        [SerializeField] private string grabTriggerParam = "Grab";
        [SerializeField] private string dashTriggerParam = "Dash";
        [SerializeField] private string blockSuccessTriggerParam = "BlockSuccess";
        [SerializeField] private string hitStunTriggerParam = "HitStun";

        private void Reset()
        {
            animator = GetComponentInChildren<Animator>();
            combatStateMachine = GetComponent<FighterCombatStateMachine>();
        }

        private void OnEnable()
        {
            if (combatStateMachine == null)
            {
                return;
            }

            combatStateMachine.OnModeChanged += HandleModeChanged;
            combatStateMachine.OnActionStateChanged += HandleActionChanged;
            combatStateMachine.OnStrikeRequested += HandleStrikeRequested;
            combatStateMachine.OnGrabRequested += HandleGrabRequested;
            combatStateMachine.OnDashRequested += HandleDashRequested;
            combatStateMachine.OnBlockSucceeded += HandleBlockSucceeded;
        }

        private void OnDisable()
        {
            if (combatStateMachine == null)
            {
                return;
            }

            combatStateMachine.OnModeChanged -= HandleModeChanged;
            combatStateMachine.OnActionStateChanged -= HandleActionChanged;
            combatStateMachine.OnStrikeRequested -= HandleStrikeRequested;
            combatStateMachine.OnGrabRequested -= HandleGrabRequested;
            combatStateMachine.OnDashRequested -= HandleDashRequested;
            combatStateMachine.OnBlockSucceeded -= HandleBlockSucceeded;
        }

        private void Update()
        {
            if (animator == null || combatStateMachine == null)
            {
                return;
            }

            animator.SetFloat(moveSpeedParam, combatStateMachine.MoveInput.magnitude);
        }

        private void HandleModeChanged(CombatMode mode)
        {
            if (animator == null)
            {
                return;
            }

            animator.SetBool(isDefenseModeParam, mode == CombatMode.Defense);
        }

        private void HandleActionChanged(CombatActionState state)
        {
            if (state != CombatActionState.HitStun || animator == null)
            {
                return;
            }

            animator.SetTrigger(hitStunTriggerParam);
        }

        private void HandleStrikeRequested()
        {
            if (animator != null)
            {
                animator.SetTrigger(strikeTriggerParam);
            }
        }

        private void HandleGrabRequested()
        {
            if (animator != null)
            {
                animator.SetTrigger(grabTriggerParam);
            }
        }

        private void HandleDashRequested()
        {
            if (animator != null)
            {
                animator.SetTrigger(dashTriggerParam);
            }
        }

        private void HandleBlockSucceeded()
        {
            if (animator != null)
            {
                animator.SetTrigger(blockSuccessTriggerParam);
            }
        }
    }
}

