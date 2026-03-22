using UnityEngine;
using UnityEngine.UI;

namespace InTheCage.UI
{
    public class DirectionIndicatorUI : MonoBehaviour
    {
        [SerializeField] private RectTransform pointerTransform;
        [SerializeField] private Image ringImage;
        [SerializeField] private Camera referenceCamera;
        [SerializeField] private float minThickness = 2f;
        [SerializeField] private float maxThickness = 8f;
        [SerializeField] private float pointerLength = 70f;

        public void SetDirection(Vector3 worldDirection)
        {
            if (pointerTransform == null)
            {
                return;
            }

            Camera cam = referenceCamera != null ? referenceCamera : Camera.main;
            if (cam == null)
            {
                return;
            }

            Vector3 localDir = cam.transform.InverseTransformDirection(worldDirection.normalized);
            Vector2 screenDir = new Vector2(localDir.x, localDir.z).normalized;
            float angle = Mathf.Atan2(screenDir.x, screenDir.y) * Mathf.Rad2Deg;

            pointerTransform.localRotation = Quaternion.Euler(0f, 0f, -angle);
            pointerTransform.anchoredPosition = screenDir * pointerLength;

            if (ringImage != null)
            {
                float emphasis = Mathf.Abs(localDir.x) + Mathf.Abs(localDir.z);
                float alpha = Mathf.Clamp01(0.25f + emphasis * 0.35f);
                Color c = ringImage.color;
                c.a = alpha;
                ringImage.color = c;
            }
        }

        public void SetThickness(float value)
        {
            if (ringImage == null)
            {
                return;
            }

            float thickness = Mathf.Lerp(minThickness, maxThickness, Mathf.Clamp01(value));
            RectTransform rect = ringImage.rectTransform;
            rect.sizeDelta = new Vector2(180f + thickness, 180f + thickness);
        }
    }
}

