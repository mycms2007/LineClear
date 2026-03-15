using UnityEngine;
using System.Collections;

public class PanelAnimator : MonoBehaviour
{
    [Header("애니메이션 설정")]
    [Range(0.1f, 1f)]
    public float openDuration = 0.25f;
    [Range(0.1f, 1f)]
    public float closeDuration = 0.2f;
    [Range(0.5f, 1f)]
    public float startScale = 0.8f;

    [Header("이징 설정")]
    public AnimationCurve openCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public AnimationCurve closeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private RectTransform rectTransform;
    private Coroutine currentAnimation;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OpenPanel()
    {
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        gameObject.SetActive(true);
        currentAnimation = StartCoroutine(OpenAnimation());
    }

    public void ClosePanel()
    {
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        currentAnimation = StartCoroutine(CloseAnimation());
    }

    IEnumerator OpenAnimation()
    {
        rectTransform.localScale = Vector3.one * startScale;
        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / openDuration;
            float curveValue = openCurve.Evaluate(t);
            rectTransform.localScale = Vector3.Lerp(Vector3.one * startScale, Vector3.one, curveValue);
            yield return null;
        }

        rectTransform.localScale = Vector3.one;
        currentAnimation = null;
    }

    IEnumerator CloseAnimation()
    {
        float elapsed = 0f;
        Vector3 startScaleValue = rectTransform.localScale;

        while (elapsed < closeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / closeDuration;
            float curveValue = closeCurve.Evaluate(t);
            rectTransform.localScale = Vector3.Lerp(startScaleValue, Vector3.one * startScale, curveValue);
            yield return null;
        }

        rectTransform.localScale = Vector3.one * startScale;
        gameObject.SetActive(false);
        currentAnimation = null;
    }

    public void CloseImmediate()
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
            currentAnimation = null;
        }

        rectTransform.localScale = Vector3.one * startScale;
        gameObject.SetActive(false);
    }
}