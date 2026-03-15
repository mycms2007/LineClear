using UnityEngine;

public class CanvasSetup : MonoBehaviour
{
    void Awake()
    {
        Canvas canvas = GetComponent<Canvas>();

        if (canvas != null)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 9999;
            canvas.overrideSorting = true;

            Debug.Log($"Canvas 설정 완료! RenderMode: {canvas.renderMode}, SortOrder: {canvas.sortingOrder}");
        }
        else
        {
            Debug.LogError("Canvas 컴포넌트가 없습니다!");
        }
    }
}