using System.Collections;
using InTheCage.ActionPrototype.Combat;
using UnityEngine;

namespace InTheCage.ActionPrototype.Player
{
    public class PlayerCombatController : MonoBehaviour
    {
        [SerializeField] private PlayerInputHandler inputHandler;
        [SerializeField] private PlayerController playerController;
        [SerializeField] private PlayerStateMachine stateMachine;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private WeaponHitbox weaponHitbox;
        [SerializeField] private AttackData[] lightCombo;
        [SerializeField] private AttackData heavyAttack;
        [SerializeField] private float comboResetSeconds = 0.8f;

        private Coroutine _actionRoutine;
        private int _comboIndex;
        private float _lastAttackTime = -10f;

        private void Reset()
        {
            inputHandler = GetComponent<PlayerInputHandler>();
            playerController = GetComponent<PlayerController>();
            stateMachine = GetComponent<PlayerStateMachine>();
            stats = GetComponent<PlayerStats>();
        }

        private void Update()
        {
            if (inputHandler == null || stateMachine == null)
            {
                return;
            }

            if (stateMachine.CurrentState == PlayerStateType.Dead)
            {
                return;
            }

            if (inputHandler.GuardHeld && !stateMachine.IsBusy())
            {
                stateMachine.SetState(PlayerStateType.Guard);
            }
            else if (stateMachine.CurrentState == PlayerStateType.Guard)
            {
                stateMachine.SetState(playerController != null && playerController.HasMoveInput ? PlayerStateType.Move : PlayerStateType.Idle);
            }

            if (inputHandler.DodgePressed)
            {
                inputHandler.ConsumeDodge();
                TryStartDodge();
            }

            if (inputHandler.HeavyAttackPressed)
            {
                inputHandler.ConsumeHeavyAttack();
                TryStartAttack(heavyAttack, resetCombo: true);
            }

            if (inputHandler.LightAttackPressed)
            {
                inputHandler.ConsumeLightAttack();
                TryStartLightCombo();
            }
        }

        private void TryStartLightCombo()
        {
            if (lightCombo == null || lightCombo.Length == 0)
            {
                return;
            }

            if (Time.time - _lastAttackTime > comboResetSeconds)
            {
                _comboIndex = 0;
            }

            AttackData attackData = lightCombo[Mathf.Clamp(_comboIndex, 0, lightCombo.Length - 1)];
            if (TryStartAttack(attackData, resetCombo: false))
            {
                _comboIndex = (_comboIndex + 1) % lightCombo.Length;
                _lastAttackTime = Time.time;
            }
        }

        private bool TryStartAttack(AttackData attackData, bool resetCombo)
        {
            if (attackData == null || stateMachine.IsBusy() || stateMachine.CurrentState == PlayerStateType.Guard)
            {
                return false;
            }

            if (_actionRoutine != null)
            {
                StopCoroutine(_actionRoutine);
            }

            _actionRoutine = StartCoroutine(PerformAttack(attackData, resetCombo));
            return true;
        }

        private void TryStartDodge()
        {
            if (stateMachine.IsBusy() || stats == null)
            {
                return;
            }

            if (_actionRoutine != null)
            {
                StopCoroutine(_actionRoutine);
            }

            _actionRoutine = StartCoroutine(PerformDodge());
        }

        private IEnumerator PerformAttack(AttackData attackData, bool resetCombo)
        {
            stateMachine.SetState(PlayerStateType.Attack);
            weaponHitbox?.BeginAttack(attackData, gameObject);

            yield return new WaitForSeconds(0.2f);

            weaponHitbox?.EndAttack();

            yield return new WaitForSeconds(0.15f);

            if (resetCombo)
            {
                _comboIndex = 0;
            }

            stateMachine.SetState(playerController != null && playerController.HasMoveInput ? PlayerStateType.Move : PlayerStateType.Idle);
            _actionRoutine = null;
        }

        private IEnumerator PerformDodge()
        {
            stateMachine.SetState(PlayerStateType.Dodge);

            float elapsed = 0f;
            Vector3 dodgeDirection = playerController != null && playerController.GetMoveDirection().sqrMagnitude > 0.001f
                ? playerController.GetMoveDirection().normalized
                : transform.forward;

            while (elapsed < stats.DodgeDuration)
            {
                float step = (stats.DodgeDistance / stats.DodgeDuration) * Time.deltaTime;
                transform.position += dodgeDirection * step;
                elapsed += Time.deltaTime;
                yield return null;
            }

            stateMachine.SetState(playerController != null && playerController.HasMoveInput ? PlayerStateType.Move : PlayerStateType.Idle);
            _actionRoutine = null;
        }
    }
}

