using UnityEngine;

namespace Quantu
{
    [DisallowMultipleComponent]
    public class SafeAreaAdapter : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Rect lastArea;
        private int lastWidth;
        private int lastHeight;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        private void OnEnable()
        {
            ApplySafeArea();
        }

        private void Update()
        {
            if (lastArea != Screen.safeArea ||
                lastWidth != Screen.width ||
                lastHeight != Screen.height)
                ApplySafeArea();
        }

        private void ApplySafeArea()
        {
            if (rectTransform == null ||
                Screen.width <= 0 || Screen.height <= 0) return;

            Rect area = Screen.safeArea;
            rectTransform.anchorMin = new Vector2(
                area.xMin / Screen.width,
                area.yMin / Screen.height);
            rectTransform.anchorMax = new Vector2(
                area.xMax / Screen.width,
                area.yMax / Screen.height);
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            lastArea = area;
            lastWidth = Screen.width;
            lastHeight = Screen.height;
        }
    }
}
