using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class OptionsButton : MonoBehaviour
{
    public GameObject dimBackground;
    public GameObject optionsUI;

    [Header("애니메이션 설정")]
    public float animationDuration = 0.25f;
    public Vector3 closedScale = new Vector3(0.9f, 0.9f, 1f);

    private Button button;
    private RectTransform optionsRect;
    private CanvasGroup optionsCanvasGroup;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OpenOptions);

        dimBackground.SetActive(false);
        optionsUI.SetActive(false);

        if (optionsUI != null)
        {
            optionsRect = optionsUI.GetComponent<RectTransform>();
            optionsCanvasGroup = optionsUI.GetComponent<CanvasGroup>();
            if (optionsCanvasGroup == null)
                optionsCanvasGroup = optionsUI.AddComponent<CanvasGroup>();
        }
    }

    void OpenOptions()
    {
        StartCoroutine(OpenWithAnimation());
    }

    IEnumerator OpenWithAnimation()
    {
        optionsRect.localScale = closedScale;
        optionsCanvasGroup.alpha = 1f;

        if (dimBackground != null)
        {
            dimBackground.SetActive(true);
            CanvasGroup dimCanvasGroup = dimBackground.GetComponent<CanvasGroup>();
            if (dimCanvasGroup == null)
                dimCanvasGroup = dimBackground.AddComponent<CanvasGroup>();
            dimCanvasGroup.alpha = 1f;
        }

        optionsUI.SetActive(true);

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            optionsRect.localScale = Vector3.Lerp(closedScale, Vector3.one, t);
            yield return null;
        }

        optionsRect.localScale = Vector3.one;
        optionsCanvasGroup.alpha = 1f;
    }
}