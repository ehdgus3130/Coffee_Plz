using UnityEngine;

namespace InTheCage.ActionPrototype.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerInputHandler inputHandler;
        [SerializeField] private PlayerStateMachine stateMachine;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private Transform cameraTransform;

        private CharacterController _characterController;
        private float _verticalVelocity;

        public Vector3 MoveDirection { get; private set; }
        public bool HasMoveInput => inputHandler != null && inputHandler.MoveInput.sqrMagnitude > 0.001f;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
        }

        private void Reset()
        {
            inputHandler = GetComponent<PlayerInputHandler>();
            stateMachine = GetComponent<PlayerStateMachine>();
            stats = GetComponent<PlayerStats>();
        }

        private void Update()
        {
            if (inputHandler == null || stats == null || _characterController == null)
            {
                return;
            }

            Vector2 moveInput = inputHandler.MoveInput;
            MoveDirection = CalculateMoveDirection(moveInput);

            if (stateMachine != null && !stateMachine.IsBusy())
            {
                stateMachine.SetState(HasMoveInput ? PlayerStateType.Move : PlayerStateType.Idle);
            }

            ApplyRotation();
            ApplyMovement();
        }

        public Vector3 GetMoveDirection()
        {
            return MoveDirection;
        }

        private Vector3 CalculateMoveDirection(Vector2 moveInput)
        {
            Transform basis = cameraTransform != null ? cameraTransform : Camera.main != null ? Camera.main.transform : transform;
            Vector3 forward = basis.forward;
            Vector3 right = basis.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 direction = forward * moveInput.y + right * moveInput.x;
            return direction.sqrMagnitude > 1f ? direction.normalized : direction;
        }

        private void ApplyRotation()
        {
            if (MoveDirection.sqrMagnitude <= 0.001f)
            {
                return;
            }

            Quaternion targetRotation = Quaternion.LookRotation(MoveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                stats.RotationSpeed * Time.deltaTime);
        }

        private void ApplyMovement()
        {
            if (_characterController.isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }

            _verticalVelocity += stats.Gravity * Time.deltaTime;

            Vector3 velocity = MoveDirection * stats.MoveSpeed;
            velocity.y = _verticalVelocity;
            _characterController.Move(velocity * Time.deltaTime);
        }
    }
}

