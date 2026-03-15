using System.Collections;
using UnityEngine;

public class HowtoPlayCloseAnimation : MonoBehaviour
{
    public float animationDuration = 0.25f;
    public Vector3 closedScale = new Vector3(0.9f, 0.9f, 1f);

    RectTransform rect;
    CanvasGroup cg;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
    }

    public void OpenWithAnimation()
    {
        StartCoroutine(CoOpen());
    }

    public void CloseWithAnimation()
    {
        StartCoroutine(CoClose());
    }

    IEnumerator CoOpen()
    {
        rect.localScale = closedScale;
        cg.alpha = 0f;
        cg.interactable = true;
        cg.blocksRaycasts = true;

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            rect.localScale = Vector3.Lerp(closedScale, Vector3.one, t);
            cg.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        rect.localScale = Vector3.one;
        cg.alpha = 1f;
    }

    IEnumerator CoClose()
    {
        float elapsed = 0f;
        Vector3 startScale = rect.localScale;
        float startAlpha = cg.alpha;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            rect.localScale = Vector3.Lerp(startScale, closedScale, t);
            cg.alpha = Mathf.Lerp(startAlpha, 0f, t);
            yield return null;
        }

        rect.localScale = closedScale;
        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = false;
    }
}