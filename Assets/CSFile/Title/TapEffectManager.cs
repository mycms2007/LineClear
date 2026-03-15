using UnityEngine;

public class TapEffectManager : MonoBehaviour
{
    public static TapEffectManager Instance;

    [Header("VFX 설정")]
    [Tooltip("탭 시 생성할 VFX 프리팹 (CFXR_Sparkle_A 등)")]
    public GameObject tapEffectPrefab;

    [Tooltip("VFX가 자동으로 사라지는 시간 (초)")]
    public float effectDuration = 1f;

    [Tooltip("VFX 크기 (기본 1.0, 작게 하려면 0.5 등)")]
    public float effectScale = 0.5f;

    [Header("VFXCanvas 설정")]
    [Tooltip("VFX 전용 Canvas (Screen Space - Camera 모드)")]
    public Canvas vfxCanvas;

    private RectTransform vfxCanvasRect;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("✅ TapEffectManager 전역 생성!");
        }
        else
        {
            Destroy(gameObject);
            Debug.Log("⚠️ TapEffectManager 중복 제거!");
            return;
        }
    }

    void Update()
    {
        // VFXCanvas 자동 찾기 (씬 전환 시)
        if (vfxCanvas == null || vfxCanvasRect == null)
        {
            FindVFXCanvas();
        }

        // 마우스 클릭 감지 (PC 테스트용)
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Input.mousePosition;
            ShowTapEffect(mousePos);
        }

        // 터치 감지 (모바일용)
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                ShowTapEffect(touch.position);
            }
        }
    }

    void FindVFXCanvas()
    {
        // VFXCanvas 찾기
        Canvas[] canvases = FindObjectsOfType<Canvas>();

        foreach (Canvas canvas in canvases)
        {
            if (canvas.name == "VFXCanvas")
            {
                vfxCanvas = canvas;
                vfxCanvasRect = canvas.GetComponent<RectTransform>();
                Debug.Log($"✅ VFXCanvas 찾음!");
                return;
            }
        }

        Debug.LogWarning("⚠️ VFXCanvas를 찾을 수 없습니다! 'VFXCanvas'라는 이름의 Canvas를 만들어주세요.");
    }

    void ShowTapEffect(Vector3 screenPosition)
    {
        if (tapEffectPrefab == null)
        {
            Debug.LogWarning("⚠️ Tap Effect Prefab이 연결되지 않았습니다!");
            return;
        }

        if (vfxCanvas == null || vfxCanvasRect == null)
        {
            Debug.LogWarning("⚠️ VFXCanvas가 없습니다!");
            FindVFXCanvas();
            return;
        }

        // ⭐ Screen Space - Camera 캔버스의 로컬 좌표로 변환
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            vfxCanvasRect,
            screenPosition,
            vfxCanvas.worldCamera, // Camera 모드라서 worldCamera 사용
            out localPoint
        );

        // VFX 생성 (VFXCanvas 자식으로)
        GameObject effect = Instantiate(tapEffectPrefab, vfxCanvas.transform);

        // 위치 설정
        RectTransform effectRect = effect.GetComponent<RectTransform>();
        if (effectRect == null)
        {
            effectRect = effect.AddComponent<RectTransform>();
        }

        effectRect.anchoredPosition = localPoint;
        effectRect.localScale = Vector3.one * effectScale;

        // Sorting Order는 VFXCanvas가 관리하므로 필요 없음!

        // 자동으로 삭제
        Destroy(effect, effectDuration);

        Debug.Log($"✨ 탭 이펙트 생성: {localPoint} (VFXCanvas 내부)");
    }
}