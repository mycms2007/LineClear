using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaApplier : MonoBehaviour
{
    private RectTransform _panel;

    void Awake()
    {
        _panel = GetComponent<RectTransform>();
        ApplySafeArea();
    }

    void ApplySafeArea()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        Rect viewport = mainCam.rect;
        _panel.anchorMin = new Vector2(viewport.x, viewport.y);
        _panel.anchorMax = new Vector2(viewport.x + viewport.width, viewport.y + viewport.height);
    }
}