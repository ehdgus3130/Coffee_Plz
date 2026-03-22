using UnityEngine;

namespace InTheCage.Combat
{
    public class PrototypeInputAdapter : MonoBehaviour
    {
        [SerializeField] private FighterCombatStateMachine combatStateMachine;
        [SerializeField] private Camera viewCamera;
        [SerializeField] private float doubleTapThresholdSeconds = 0.25f;

        private float _lastTapW = -10f;
        private float _lastTapA = -10f;
        private float _lastTapS = -10f;
        private float _lastTapD = -10f;

        private void Update()
        {
            if (combatStateMachine == null)
            {
                return;
            }

            Vector2 moveInput = new Vector2(
                (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f),
                (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f)
            );

            combatStateMachine.SetMoveInput(moveInput.normalized);

            UpdateAimFromCamera();
            HandleDoubleTapDash();

            if (Input.GetKeyDown(KeyCode.Space))
            {
                combatStateMachine.ToggleMode();
            }

            if (Input.GetMouseButtonDown(0))
            {
                combatStateMachine.RequestStrike();
            }

            if (Input.GetMouseButtonDown(1))
            {
                combatStateMachine.RequestGrab();
            }
        }

        private void HandleDoubleTapDash()
        {
            float now = Time.time;

            if (Input.GetKeyDown(KeyCode.W))
            {
                if (now - _lastTapW <= doubleTapThresholdSeconds)
                {
                    combatStateMachine.RequestDash();
                }
                _lastTapW = now;
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                if (now - _lastTapA <= doubleTapThresholdSeconds)
                {
                    combatStateMachine.RequestDash();
                }
                _lastTapA = now;
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                if (now - _lastTapS <= doubleTapThresholdSeconds)
                {
                    combatStateMachine.RequestDash();
                }
                _lastTapS = now;
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                if (now - _lastTapD <= doubleTapThresholdSeconds)
                {
                    combatStateMachine.RequestDash();
                }
                _lastTapD = now;
            }
        }

        private void UpdateAimFromCamera()
        {
            Camera cam = viewCamera != null ? viewCamera : Camera.main;
            if (cam == null)
            {
                return;
            }

            Vector3 forward = cam.transform.forward;
            forward.y = 0f;

            if (forward.sqrMagnitude > 0.001f)
            {
                combatStateMachine.SetAimDirection(forward.normalized);
            }
        }
    }
}

