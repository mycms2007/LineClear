using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CloseUIButton : MonoBehaviour
{
    [Header("닫을 대상")]
    public GameObject targetUI;
    public GameObject dimBackground;

    [Header("애니메이션 설정")]
    public float animationDuration = 0.25f;
    public Vector3 closedScale = new Vector3(0.9f, 0.9f, 1f);

    private Button button;
    private RectTransform targetRect;
    private CanvasGroup targetCanvasGroup;

    public bool IsOpen => targetUI != null && targetUI.activeSelf;

    void Start()
    {
        button = GetComponent<Button>();
        if (button != null)
            button.onClick.AddListener(OnCloseClicked);

        if (targetUI != null)
        {
            targetRect = targetUI.GetComponent<RectTransform>();
            targetCanvasGroup = targetUI.GetComponent<CanvasGroup>();
            if (targetCanvasGroup == null)
                targetCanvasGroup = targetUI.AddComponent<CanvasGroup>();
        }
    }

    void OnCloseClicked()
    {
        CloseFromManager();
    }

    public void CloseFromManager()
    {
        if (targetUI != null && targetUI.activeSelf)
        {
            StopAllCoroutines();
            StartCoroutine(CloseWithAnimation());
        }
    }

    IEnumerator CloseWithAnimation()
    {
        float elapsed = 0f;
        Vector3 startScale = targetRect.localScale;
        float startAlpha = targetCanvasGroup.alpha;

        CanvasGroup dimCanvasGroup = null;
        float dimStartAlpha = 1f;
        if (dimBackground != null)
        {
            dimCanvasGroup = dimBackground.GetComponent<CanvasGroup>();
            if (dimCanvasGroup == null)
                dimCanvasGroup = dimBackground.AddComponent<CanvasGroup>();
            dimStartAlpha = dimCanvasGroup.alpha;
        }

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;

            targetRect.localScale = Vector3.Lerp(startScale, closedScale, t);
            targetCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);

            if (dimCanvasGroup != null)
                dimCanvasGroup.alpha = Mathf.Lerp(dimStartAlpha, 0f, t);

            yield return null;
        }

        targetRect.localScale = closedScale;
        targetCanvasGroup.alpha = 0f;
        targetUI.SetActive(false);

        if (dimBackground != null)
        {
            if (dimCanvasGroup != null)
                dimCanvasGroup.alpha = 0f;
            dimBackground.SetActive(false);
        }

        FirstTimeTutorialManager ftm = FindObjectOfType<FirstTimeTutorialManager>();
        if (ftm != null)
            ftm.MarkTutorialAsSeen();
    }

    public void OpenWithAnimation()
    {
        if (targetUI != null)
        {
            StopAllCoroutines();
            StartCoroutine(OpenAnimation());
        }
    }

    IEnumerator OpenAnimation()
    {
        targetRect.localScale = closedScale;
        targetCanvasGroup.alpha = 0f;
        targetUI.SetActive(true);

        if (dimBackground != null)
        {
            dimBackground.SetActive(true);

            CanvasGroup dimCanvasGroup = dimBackground.GetComponent<CanvasGroup>();
            if (dimCanvasGroup == null)
                dimCanvasGroup = dimBackground.AddComponent<CanvasGroup>();
            dimCanvasGroup.alpha = 1f;
        }

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;

            targetRect.localScale = Vector3.Lerp(closedScale, Vector3.one, t);
            targetCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }

        targetRect.localScale = Vector3.one;
        targetCanvasGroup.alpha = 1f;
    }
}