using UnityEngine;
using System.Collections;

public class FirstTimeTutorialManager : MonoBehaviour
{
    [Header("재활용할 기존 패널")]
    public GameObject tutorialPanel;
    public GameObject dimBackground;

    [Header("애니메이션 설정")]
    public float animationDuration = 0.25f;
    public Vector3 closedScale = new Vector3(0.9f, 0.9f, 1f);

    [Header("자동 오픈 딜레이")]
    public float openDelay = 1.5f;

    private RectTransform panelRect;
    private CanvasGroup panelCanvasGroup;
    private const string TUTORIAL_KEY = "HasSeenFirstTutorial";

    void Start()
    {
        // 이미 본 적 있으면 실행 안 함
        if (PlayerPrefs.GetInt(TUTORIAL_KEY, 0) == 1)
            return;

        if (tutorialPanel != null)
        {
            panelRect = tutorialPanel.GetComponent<RectTransform>();
            panelCanvasGroup = tutorialPanel.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
                panelCanvasGroup = tutorialPanel.AddComponent<CanvasGroup>();
        }

        StartCoroutine(AutoOpenTutorial());
    }

    IEnumerator AutoOpenTutorial()
    {
        yield return new WaitForSeconds(openDelay);

        panelRect.localScale = closedScale;
        panelCanvasGroup.alpha = 1f;

        if (dimBackground != null)
        {
            dimBackground.SetActive(true);
            CanvasGroup dimCG = dimBackground.GetComponent<CanvasGroup>();
            if (dimCG == null)
                dimCG = dimBackground.AddComponent<CanvasGroup>();
            dimCG.alpha = 1f;
        }

        tutorialPanel.SetActive(true);

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;
            panelRect.localScale = Vector3.Lerp(closedScale, Vector3.one, t);
            yield return null;
        }

        panelRect.localScale = Vector3.one;
        panelCanvasGroup.alpha = 1f;
    }

    public void MarkTutorialAsSeen()
    {
        PlayerPrefs.SetInt(TUTORIAL_KEY, 1);
        PlayerPrefs.Save();
    }
}