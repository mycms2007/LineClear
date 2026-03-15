using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class CanvasSortingOrder : MonoBehaviour
{
    [Header("Sorting 설정")]
    public string sortingLayerName = "Default";
    public int sortingOrder = 0;

    private Canvas canvas;

    void Awake()
    {
        canvas = GetComponent<Canvas>();

        if (canvas == null)
        {
            canvas = gameObject.AddComponent<Canvas>();
        }

        canvas.overrideSorting = true;
        canvas.sortingLayerName = sortingLayerName;
        canvas.sortingOrder = sortingOrder;

        // GraphicRaycaster 제거 또는 비활성화
        GraphicRaycaster raycaster = GetComponent<GraphicRaycaster>();
        if (raycaster != null)
        {
            raycaster.enabled = false;
        }
    }

    void OnValidate()
    {
        if (canvas == null)
            canvas = GetComponent<Canvas>();

        if (canvas != null)
        {
            canvas.overrideSorting = true;
            canvas.sortingLayerName = sortingLayerName;
            canvas.sortingOrder = sortingOrder;
        }
    }
}