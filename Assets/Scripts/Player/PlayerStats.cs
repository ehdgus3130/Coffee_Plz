using UnityEngine;

namespace InTheCage.ActionPrototype.Player
{
    public class PlayerStats : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float rotationSpeed = 12f;
        [SerializeField] private float gravity = -25f;
        [SerializeField] private float dodgeDistance = 4f;
        [SerializeField] private float dodgeDuration = 0.35f;

        public float MoveSpeed => moveSpeed;
        public float RotationSpeed => rotationSpeed;
        public float Gravity => gravity;
        public float DodgeDistance => dodgeDistance;
        public float DodgeDuration => dodgeDuration;
    }
}

