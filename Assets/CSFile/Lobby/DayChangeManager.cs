using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DayChangeManager : MonoBehaviour
{
    public static DayChangeManager Instance;

    [Header("패널")]
    public GameObject dayChangePanel;
    public Button mainMenuButton;

    [Header("애니메이션 설정")]
    public float animationDuration = 0.3f;
    public Vector3 initialScale = new Vector3(0.5f, 0.5f, 1f);

    private RectTransform panelRectTransform;
    private CanvasGroup canvasGroup;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (dayChangePanel != null)
        {
            panelRectTransform = dayChangePanel.GetComponent<RectTransform>();

            canvasGroup = dayChangePanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = dayChangePanel.AddComponent<CanvasGroup>();

            dayChangePanel.SetActive(false);
        }

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(OnMainMenuButtonClick);
    }

    public void ShowDayChangePanel()
    {
        if (dayChangePanel == null) return;
        StartCoroutine(ShowPanelWithAnimation());
    }

    IEnumerator ShowPanelWithAnimation()
    {
        dayChangePanel.SetActive(true);

        panelRectTransform.localScale = initialScale;
        canvasGroup.alpha = 0f;

        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;

            panelRectTransform.localScale = Vector3.Lerp(initialScale, Vector3.one, t);
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);

            yield return null;
        }

        panelRectTransform.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
    }

    void OnMainMenuButtonClick()
    {
        StartCoroutine(HidePanelWithAnimation());
    }

    IEnumerator HidePanelWithAnimation()
    {
        float elapsed = 0f;
        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / animationDuration;

            panelRectTransform.localScale = Vector3.Lerp(Vector3.one, initialScale, t);
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);

            yield return null;
        }

        panelRectTransform.localScale = initialScale;
        canvasGroup.alpha = 0f;
        dayChangePanel.SetActive(false);
    }
}