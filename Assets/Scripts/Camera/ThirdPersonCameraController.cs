using InTheCage.ActionPrototype.Player;
using UnityEngine;

namespace InTheCage.ActionPrototype.CameraSystem
{
    public class ThirdPersonCameraController : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private PlayerInputHandler inputHandler;
        [SerializeField] private Transform pivot;
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private float distance = 5f;
        [SerializeField] private float sensitivity = 120f;
        [SerializeField] private float minPitch = -30f;
        [SerializeField] private float maxPitch = 60f;
        [SerializeField] private Vector3 targetOffset = new Vector3(0f, 1.6f, 0f);

        private float _yaw;
        private float _pitch = 12f;

        private void Reset()
        {
            controlledCamera = GetComponentInChildren<Camera>();
        }

        private void LateUpdate()
        {
            if (target == null || pivot == null)
            {
                return;
            }

            Vector2 lookInput = inputHandler != null ? inputHandler.LookInput : Vector2.zero;
            _yaw += lookInput.x * sensitivity * Time.deltaTime;
            _pitch -= lookInput.y * sensitivity * Time.deltaTime;
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

            Vector3 followPosition = target.position + targetOffset;
            transform.position = followPosition;
            transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);

            pivot.localPosition = new Vector3(0f, 0f, -distance);

            if (controlledCamera != null)
            {
                controlledCamera.transform.LookAt(followPosition);
            }
        }
    }
}

