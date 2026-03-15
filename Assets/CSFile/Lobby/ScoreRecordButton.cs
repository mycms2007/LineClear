using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScoreRecordButton : MonoBehaviour
{
    public GameObject dimBackground;
    public GameObject scoreInvenUI;

    [Header("애니메이션 설정")]
    public float animationDuration = 0.25f;
    public Vector3 closedScale = new Vector3(0.9f, 0.9f, 1f);

    private Button button;
    private RectTransform scoreInvenRect;
    private CanvasGroup scoreInvenCanvasGroup;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OpenScoreInven);

        if (dimBackground != null)
            dimBackground.SetActive(false);

        if (scoreInvenUI != null)
        {
            scoreInvenUI.SetActive(false);
            scoreInvenRect = scoreInvenUI.GetComponent<RectTransform>();
            scoreInvenCanvasGroup = scoreInvenUI.GetComponent<CanvasGroup>();
            if (scoreInvenCanvasGroup == null)
                scoreInvenCanvasGroup = scoreInvenUI.AddComponent<CanvasGroup>();
        }
    }

    void OpenScoreInven()
    {
        StartCoroutine(OpenWithAnimation());
    }

    IEnumerator OpenWithAnimation()
    {
        scoreInvenRect.localScale = closedScale;
        scoreInvenCanvasGroup.alpha = 1f;

        if (dimBackground != null)
        {
            dimBackground.SetActive(true);
            CanvasGroup dimCanvasGroup = dimBackground.GetComponent<CanvasGroup>();
            if (dimCanvasGroup == null)
                dimCanvasGroup = dimBackground.AddComponent<CanvasGroup>();
            dimCanvasGroup.alpha = 1f;
        }

        scoreInvenUI.SetActive(true);

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            scoreInvenRect.localScale = Vector3.Lerp(closedScale, Vector3.one, t);
            yield return null;
        }

        scoreInvenRect.localScale = Vector3.one;
        scoreInvenCanvasGroup.alpha = 1f;
    }
}