using UnityEngine;
using UnityEngine.InputSystem;

namespace InTheCage.ActionPrototype.Player
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference lookAction;
        [SerializeField] private InputActionReference lightAttackAction;
        [SerializeField] private InputActionReference heavyAttackAction;
        [SerializeField] private InputActionReference dodgeAction;
        [SerializeField] private InputActionReference guardAction;

        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool GuardHeld { get; private set; }
        public bool LightAttackPressed { get; private set; }
        public bool HeavyAttackPressed { get; private set; }
        public bool DodgePressed { get; private set; }

        private void OnEnable()
        {
            Enable(moveAction);
            Enable(lookAction);
            Enable(lightAttackAction);
            Enable(heavyAttackAction);
            Enable(dodgeAction);
            Enable(guardAction);
        }

        private void OnDisable()
        {
            Disable(moveAction);
            Disable(lookAction);
            Disable(lightAttackAction);
            Disable(heavyAttackAction);
            Disable(dodgeAction);
            Disable(guardAction);
        }

        private void Update()
        {
            MoveInput = ReadVector2(moveAction);
            LookInput = ReadVector2(lookAction);
            GuardHeld = ReadButton(guardAction);
            LightAttackPressed = WasPressedThisFrame(lightAttackAction);
            HeavyAttackPressed = WasPressedThisFrame(heavyAttackAction);
            DodgePressed = WasPressedThisFrame(dodgeAction);
        }

        public void ConsumeLightAttack()
        {
            LightAttackPressed = false;
        }

        public void ConsumeHeavyAttack()
        {
            HeavyAttackPressed = false;
        }

        public void ConsumeDodge()
        {
            DodgePressed = false;
        }

        private static void Enable(InputActionReference actionReference)
        {
            actionReference?.action?.Enable();
        }

        private static void Disable(InputActionReference actionReference)
        {
            actionReference?.action?.Disable();
        }

        private static Vector2 ReadVector2(InputActionReference actionReference)
        {
            return actionReference?.action != null ? actionReference.action.ReadValue<Vector2>() : Vector2.zero;
        }

        private static bool ReadButton(InputActionReference actionReference)
        {
            return actionReference?.action != null && actionReference.action.IsPressed();
        }

        private static bool WasPressedThisFrame(InputActionReference actionReference)
        {
            return actionReference?.action != null && actionReference.action.WasPressedThisFrame();
        }
    }
}

