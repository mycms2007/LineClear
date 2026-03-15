using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class TapEffectManager_Ripple : MonoBehaviour
{
    [Header("리플 설정")]
    [Tooltip("동심원 개수")]
    [Range(1, 5)]
    public int rippleCount = 3;

    [Tooltip("최대 크기 (픽셀)")]
    [Range(50f, 500f)]
    public float maxSize = 300f;

    [Tooltip("애니메이션 시간 (초)")]
    [Range(0.1f, 2f)]
    public float animationDuration = 0.8f;

    [Tooltip("각 동심원 시작 딜레이 (초)")]
    [Range(0f, 0.5f)]
    public float rippleDelay = 0.1f;

    [Tooltip("링 두께 (픽셀)")]
    [Range(1f, 20f)]
    public float ringThickness = 5f;

    [Header("색상 설정")]
    public Color rippleColor = Color.white;

    [Tooltip("Emission 강도 (HDR)")]
    [Range(0f, 5f)]
    public float emissionIntensity = 2f;

    [Header("디버그")]
    public bool showDebugLog = false;

    private Canvas effectCanvas;
    private RectTransform maskContainerRect;
    private Material rippleMaterial;
    private RectMask2D rectMask;

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        CreateEffectCanvas();
        CreateRippleMaterial();
    }

    void CreateEffectCanvas()
    {
        GameObject canvasObj = new GameObject("Ripple_Canvas");
        canvasObj.layer = LayerMask.NameToLayer("UI");

        effectCanvas = canvasObj.AddComponent<Canvas>();
        effectCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        effectCanvas.sortingOrder = 32767;

        var raycaster = canvasObj.AddComponent<GraphicRaycaster>();
        raycaster.blockingObjects = GraphicRaycaster.BlockingObjects.None;

        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);

        CanvasGroup canvasGroup = canvasObj.AddComponent<CanvasGroup>();
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        // ⭐⭐⭐ RectMask2D 적용할 영역 추가 ⭐⭐⭐
        GameObject maskContainer = new GameObject("MaskContainer");
        maskContainer.transform.SetParent(canvasObj.transform, false);

        maskContainerRect = maskContainer.AddComponent<RectTransform>();
        maskContainerRect.anchorMin = Vector2.zero;
        maskContainerRect.anchorMax = Vector2.one;
        maskContainerRect.offsetMin = Vector2.zero;
        maskContainerRect.offsetMax = Vector2.zero;

        rectMask = maskContainer.AddComponent<RectMask2D>();

        DontDestroyOnLoad(canvasObj);

        if (showDebugLog)
            Debug.Log($"✅ Ripple Canvas 생성 및 DontDestroyOnLoad 적용");
    }

    void CreateRippleMaterial()
    {
        rippleMaterial = new Material(Shader.Find("UI/Default"));

        if (showDebugLog)
            Debug.Log($"✅ Ripple Material 생성");
    }

    void LateUpdate()
    {
        if (maskContainerRect != null && Camera.main != null)
        {
            UpdateMaskArea();
        }
    }

    void UpdateMaskArea()
    {
        Rect viewport = Camera.main.rect;

        // ⭐ 거의 끝까지 (0.1% = 약 2픽셀 정도만 여유)
        float inset = 0.001f;

        maskContainerRect.anchorMin = new Vector2(
            viewport.x + inset,
            viewport.y + inset
        );
        maskContainerRect.anchorMax = new Vector2(
            viewport.x + viewport.width - inset,
            viewport.y + viewport.height - inset
        );
        maskContainerRect.offsetMin = Vector2.zero;
        maskContainerRect.offsetMax = Vector2.zero;
        maskContainerRect.pivot = new Vector2(0.5f, 0.5f);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ShowRippleEffect(Input.mousePosition);
        }

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            ShowRippleEffect(Input.GetTouch(0).position);
        }
    }

    void ShowRippleEffect(Vector3 screenPosition)
    {
        if (effectCanvas == null || maskContainerRect == null)
        {
            Debug.LogWarning("⚠️ Canvas 없음!");
            return;
        }

        // ⭐⭐⭐ MaskContainer 기준으로 직접 변환 (Anchor 방식이니 자동 정렬) ⭐⭐⭐
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            maskContainerRect,
            screenPosition,
            null,
            out localPoint
        );

        for (int i = 0; i < rippleCount; i++)
        {
            StartCoroutine(CreateRipple(localPoint, i * rippleDelay));
        }

        if (showDebugLog)
            Debug.Log($"✨ 리플 이펙트 생성: Screen({screenPosition}), Local({localPoint})");
    }

    IEnumerator CreateRipple(Vector2 position, float delay)
    {
        if (delay > 0)
            yield return new WaitForSecondsRealtime(delay);

        GameObject rippleObj = new GameObject("Ripple");
        rippleObj.transform.SetParent(maskContainerRect.transform, false);

        Image rippleImage = rippleObj.AddComponent<Image>();
        rippleImage.sprite = CreateCircleSprite();
        rippleImage.color = rippleColor * emissionIntensity;
        rippleImage.raycastTarget = false;
        rippleImage.material = rippleMaterial;

        RectTransform rectTransform = rippleImage.rectTransform;
        rectTransform.anchoredPosition = position;
        rectTransform.sizeDelta = Vector2.zero;

        Outline outline = rippleObj.AddComponent<Outline>();
        outline.effectColor = rippleColor * emissionIntensity;
        outline.effectDistance = new Vector2(ringThickness, ringThickness);
        outline.useGraphicAlpha = true;

        float elapsed = 0f;
        Vector2 startSize = Vector2.zero;
        Vector2 endSize = Vector2.one * maxSize;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;

            rectTransform.sizeDelta = Vector2.Lerp(startSize, endSize, t);

            Color color = rippleColor * emissionIntensity;
            color.a = Mathf.Lerp(1f, 0f, t);
            rippleImage.color = color;

            outline.effectColor = color;

            yield return null;
        }

        Destroy(rippleObj);
    }

    Sprite CreateCircleSprite()
    {
        int size = 128;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);

        Color[] pixels = new Color[size * size];
        Vector2 center = new Vector2(size / 2f, size / 2f);
        float radius = size / 2f - 2f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 pos = new Vector2(x, y);
                float dist = Vector2.Distance(pos, center);

                float innerRadius = radius - ringThickness;
                if (dist > innerRadius && dist < radius)
                {
                    pixels[y * size + x] = Color.white;
                }
                else
                {
                    pixels[y * size + x] = Color.clear;
                }
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f),
            100f
        );
    }

    [ContextMenu("테스트: 화면 중앙")]
    void TestEffectAtCenter()
    {
        ShowRippleEffect(new Vector3(Screen.width / 2f, Screen.height / 2f, 0));
    }
}