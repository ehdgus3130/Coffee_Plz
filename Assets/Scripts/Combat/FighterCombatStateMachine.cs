using System;
using UnityEngine;

namespace InTheCage.Combat
{
    public enum CombatMode
    {
        Attack,
        Defense
    }

    public enum CombatActionState
    {
        Idle,
        Move,
        Dash,
        Strike,
        Grab,
        BlockSuccess,
        HitStun
    }

    public class FighterCombatStateMachine : MonoBehaviour
    {
        [Header("Tuning")]
        [SerializeField] private float dashDuration = 0.25f;
        [SerializeField] private float strikeDuration = 0.35f;
        [SerializeField] private float grabDuration = 0.45f;
        [SerializeField] private float blockSuccessDuration = 0.2f;
        [SerializeField] private float hitStunDuration = 0.4f;

        public CombatMode CurrentMode { get; private set; } = CombatMode.Attack;
        public CombatActionState CurrentActionState { get; private set; } = CombatActionState.Idle;
        public Vector2 MoveInput { get; private set; }
        public Vector3 AimDirection { get; private set; } = Vector3.forward;

        public event Action<CombatMode> OnModeChanged;
        public event Action<CombatActionState> OnActionStateChanged;
        public event Action OnStrikeRequested;
        public event Action OnGrabRequested;
        public event Action OnDashRequested;
        public event Action OnBlockSucceeded;

        private float _actionLockRemaining;

        private void Update()
        {
            if (_actionLockRemaining > 0f)
            {
                _actionLockRemaining -= Time.deltaTime;
                if (_actionLockRemaining <= 0f)
                {
                    SetActionState(MoveInput.sqrMagnitude > 0.001f ? CombatActionState.Move : CombatActionState.Idle);
                }
            }
            else
            {
                SetActionState(MoveInput.sqrMagnitude > 0.001f ? CombatActionState.Move : CombatActionState.Idle);
            }
        }

        public void SetMoveInput(Vector2 input)
        {
            MoveInput = input;
        }

        public void SetAimDirection(Vector3 worldDirection)
        {
            if (worldDirection.sqrMagnitude < 0.001f)
            {
                return;
            }

            AimDirection = worldDirection.normalized;
        }

        public void ToggleMode()
        {
            CurrentMode = CurrentMode == CombatMode.Attack ? CombatMode.Defense : CombatMode.Attack;
            OnModeChanged?.Invoke(CurrentMode);
        }

        public void RequestDash()
        {
            if (!CanStartAction())
            {
                return;
            }

            SetActionState(CombatActionState.Dash);
            LockAction(dashDuration);
            OnDashRequested?.Invoke();
        }

        public void RequestStrike()
        {
            if (CurrentMode != CombatMode.Attack || !CanStartAction())
            {
                return;
            }

            SetActionState(CombatActionState.Strike);
            LockAction(strikeDuration);
            OnStrikeRequested?.Invoke();
        }

        public void RequestGrab()
        {
            if (CurrentMode != CombatMode.Attack || !CanStartAction())
            {
                return;
            }

            SetActionState(CombatActionState.Grab);
            LockAction(grabDuration);
            OnGrabRequested?.Invoke();
        }

        public void ResolveIncomingHit(bool directionMatchedWhileDefending)
        {
            if (CurrentMode == CombatMode.Defense && directionMatchedWhileDefending)
            {
                SetActionState(CombatActionState.BlockSuccess);
                LockAction(blockSuccessDuration);
                OnBlockSucceeded?.Invoke();
                return;
            }

            SetActionState(CombatActionState.HitStun);
            LockAction(hitStunDuration);
        }

        private bool CanStartAction()
        {
            return _actionLockRemaining <= 0f;
        }

        private void LockAction(float duration)
        {
            _actionLockRemaining = Mathf.Max(_actionLockRemaining, duration);
        }

        private void SetActionState(CombatActionState next)
        {
            if (CurrentActionState == next)
            {
                return;
            }

            CurrentActionState = next;
            OnActionStateChanged?.Invoke(next);
        }
    }
}

