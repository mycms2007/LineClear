using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverManager : MonoBehaviour
{
    [Header("First Game Over (광고 가능)")]
    public GameObject firstGameOverPanel;
    public TextMeshProUGUI firstScoreText;

    [Header("Second Game Over (광고 시청 후)")]
    public GameObject secondGameOverPanel;
    public TextMeshProUGUI secondScoreText;

    [Header("Purchased Game Over (광고 제거 구매자용)")]
    public GameObject purchasedGameOverPanel;
    public TextMeshProUGUI purchasedScoreText;

    [Header("Purchased Second Game Over (광고 제거 구매자 + 광고 생략 후)")]
    public GameObject purchasedSecondGameOverPanel;
    public TextMeshProUGUI purchasedSecondScoreText;
    public TextMeshProUGUI tipText;

    [Header("팁 리스트")]
    [TextArea(2, 3)]
    public string[] tips = new string[]
    {
        "화투는 조선시대부터 전해진 전통 놀이입니다",
        "콤보를 활용하면 더 높은 점수를 얻을 수 있어요!",
        "피버 게이지를 채워 특별 보너스를 받으세요!",
        "빠르게 매칭할수록 높은 판정을 받습니다!",
        "매일 도전하면 실력이 쑥쑥 늘어납니다!",
        "같은 종류의 카드 3장을 모으면 보너스 점수!",
        "시간이 부족하면 광고를 시청해 보세요",
        "연속으로 매칭하면 콤보가 쌓입니다",
        "화투패는 총 48장으로 구성되어 있습니다",
        "집중력을 유지하면 더 좋은 성적을 낼 수 있어요!"
    };

    [Header("Thank You Panel (구매 감사)")]
    public GameObject thankYouPanel;

    [Header("Purchase Button (구매 버튼)")]
    public Button purchaseButton;
    public TextMeshProUGUI purchaseButtonText;

    [Header("Animation Settings")]
    public float animationDuration = 0.5f;
    public AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    public float initialScale = 0.1f;

    private RectTransform currentPanelRect;
    private CanvasGroup currentCanvasGroup;

    private void Awake()
    {
        if (firstGameOverPanel != null)
        {
            if (firstGameOverPanel.GetComponent<CanvasGroup>() == null)
                firstGameOverPanel.AddComponent<CanvasGroup>();
            firstGameOverPanel.SetActive(false);
        }

        if (secondGameOverPanel != null)
        {
            if (secondGameOverPanel.GetComponent<CanvasGroup>() == null)
                secondGameOverPanel.AddComponent<CanvasGroup>();
            secondGameOverPanel.SetActive(false);
        }

        if (purchasedGameOverPanel != null)
        {
            if (purchasedGameOverPanel.GetComponent<CanvasGroup>() == null)
                purchasedGameOverPanel.AddComponent<CanvasGroup>();
            purchasedGameOverPanel.SetActive(false);
        }

        if (purchasedSecondGameOverPanel != null)
        {
            if (purchasedSecondGameOverPanel.GetComponent<CanvasGroup>() == null)
                purchasedSecondGameOverPanel.AddComponent<CanvasGroup>();
            purchasedSecondGameOverPanel.SetActive(false);
        }

        if (thankYouPanel != null)
        {
            if (thankYouPanel.GetComponent<CanvasGroup>() == null)
                thankYouPanel.AddComponent<CanvasGroup>();
            thankYouPanel.SetActive(false);
        }
    }

    public void ShowFirstGameOver(int finalScore)
    {
        if (firstGameOverPanel == null) return;

        if (firstScoreText != null)
            firstScoreText.text = finalScore.ToString();

        firstGameOverPanel.SetActive(true);
        currentPanelRect = firstGameOverPanel.GetComponent<RectTransform>();
        currentCanvasGroup = firstGameOverPanel.GetComponent<CanvasGroup>();

        StartCoroutine(GameOverAnimation());
    }

    public void ShowSecondGameOver(int finalScore)
    {
        if (secondGameOverPanel == null) return;

        if (secondScoreText != null)
            secondScoreText.text = finalScore.ToString();

        secondGameOverPanel.SetActive(true);
        currentPanelRect = secondGameOverPanel.GetComponent<RectTransform>();
        currentCanvasGroup = secondGameOverPanel.GetComponent<CanvasGroup>();

        StartCoroutine(GameOverAnimation());
    }

    public void ShowPurchasedGameOver(int finalScore)
    {
        if (purchasedGameOverPanel == null) return;

        if (purchasedScoreText != null)
            purchasedScoreText.text = finalScore.ToString();

        purchasedGameOverPanel.SetActive(true);
        currentPanelRect = purchasedGameOverPanel.GetComponent<RectTransform>();
        currentCanvasGroup = purchasedGameOverPanel.GetComponent<CanvasGroup>();

        StartCoroutine(GameOverAnimation());
    }

    public void ShowPurchasedSecondGameOver(int finalScore)
    {
        if (purchasedSecondGameOverPanel == null) return;

        if (purchasedSecondScoreText != null)
            purchasedSecondScoreText.text = finalScore.ToString();

        if (tipText != null && tips.Length > 0)
        {
            int randomIndex = Random.Range(0, tips.Length);
            tipText.text = tips[randomIndex];
        }

        purchasedSecondGameOverPanel.SetActive(true);
        currentPanelRect = purchasedSecondGameOverPanel.GetComponent<RectTransform>();
        currentCanvasGroup = purchasedSecondGameOverPanel.GetComponent<CanvasGroup>();

        StartCoroutine(GameOverAnimation());
    }

    private IEnumerator GameOverAnimation()
    {
        currentPanelRect.localScale = Vector3.one * initialScale;
        currentCanvasGroup.alpha = 0f;

        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float normalizedTime = elapsedTime / animationDuration;

            float curveValue = scaleCurve.Evaluate(normalizedTime);
            float currentScale = Mathf.Lerp(initialScale, 1f, curveValue);

            currentPanelRect.localScale = Vector3.one * currentScale;
            currentCanvasGroup.alpha = Mathf.Lerp(0f, 1f, normalizedTime);

            yield return null;
        }

        currentPanelRect.localScale = Vector3.one;
        currentCanvasGroup.alpha = 1f;
        currentCanvasGroup.interactable = true;
        currentCanvasGroup.blocksRaycasts = true;
    }

    public void CloseFirstPanelAndApplyBonus()
    {
        if (AdManager.Instance != null)
        {
            bool isReady = AdManager.Instance.IsAdReady();

            if (isReady)
            {
                AdManager.Instance.ShowRewardedAd(() =>
                {
                    StartCoroutine(CloseFirstPanelCoroutine());
                });
            }
            else
            {
                StartCoroutine(CloseFirstPanelCoroutine());
            }
        }
        else
        {
            StartCoroutine(CloseFirstPanelCoroutine());
        }
    }

    private IEnumerator CloseFirstPanelCoroutine()
    {
        if (firstGameOverPanel == null) yield break;

        RectTransform panelRect = firstGameOverPanel.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = firstGameOverPanel.GetComponent<CanvasGroup>();

        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float normalizedTime = elapsedTime / animationDuration;

            float curveValue = scaleCurve.Evaluate(1f - normalizedTime);
            float currentScale = Mathf.Lerp(initialScale, 1f, curveValue);

            panelRect.localScale = Vector3.one * currentScale;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, normalizedTime);

            yield return null;
        }

        panelRect.localScale = Vector3.one * initialScale;
        canvasGroup.alpha = 0f;
        firstGameOverPanel.SetActive(false);

        GameManager.Instance.OnAdWatched();
    }

    public void ClosePurchasedPanelAndApplyBonus()
    {
        StartCoroutine(ClosePurchasedPanelCoroutine());
    }

    private IEnumerator ClosePurchasedPanelCoroutine()
    {
        if (purchasedGameOverPanel == null) yield break;

        RectTransform panelRect = purchasedGameOverPanel.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = purchasedGameOverPanel.GetComponent<CanvasGroup>();

        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float normalizedTime = elapsedTime / animationDuration;

            float curveValue = scaleCurve.Evaluate(1f - normalizedTime);
            float currentScale = Mathf.Lerp(initialScale, 1f, curveValue);

            panelRect.localScale = Vector3.one * currentScale;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, normalizedTime);

            yield return null;
        }

        panelRect.localScale = Vector3.one * initialScale;
        canvasGroup.alpha = 0f;
        purchasedGameOverPanel.SetActive(false);

        GameManager.Instance.OnAdSkipped();
    }

    public void OnPurchaseAdRemovalClick()
    {
        if (IAPManager.Instance != null)
        {
            IAPManager.Instance.BuyRemoveAds(
                onSuccess: () => { OnPurchaseSuccess(); },
                onFailed: () => { OnPurchaseFailed(); }
            );
        }
        else
        {
            // IAP 없으면 테스트 모드로
            PlayerManager.Instance?.PurchaseAdRemoval();
            OnPurchaseSuccess();
        }
    }

    void OnPurchaseSuccess()
    {
        ShowThankYouPanel();
    }

    void OnPurchaseFailed()
    {
        HideAllPanels();

        if (GameManager.Instance != null)
            GameManager.Instance.ReturnToLobby();
        else
            SceneManager.LoadScene("LobbyScene");
    }

    private void ShowThankYouPanel()
    {
        if (thankYouPanel != null)
        {
            thankYouPanel.SetActive(true);

            RectTransform panelRect = thankYouPanel.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = thankYouPanel.GetComponent<CanvasGroup>();

            StartCoroutine(ShowThankYouAnimation(panelRect, canvasGroup));
        }
    }

    private IEnumerator ShowThankYouAnimation(RectTransform panelRect, CanvasGroup canvasGroup)
    {
        panelRect.localScale = Vector3.one * initialScale;
        canvasGroup.alpha = 0f;

        float elapsedTime = 0f;

        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float normalizedTime = elapsedTime / animationDuration;

            float curveValue = scaleCurve.Evaluate(normalizedTime);
            float currentScale = Mathf.Lerp(initialScale, 1f, curveValue);

            panelRect.localScale = Vector3.one * currentScale;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, normalizedTime);

            yield return null;
        }

        panelRect.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }

    public void OnThankYouConfirmClick()
    {
        StartCoroutine(CloseThankYouPanel());
    }

    private IEnumerator CloseThankYouPanel()
    {
        if (thankYouPanel != null)
        {
            RectTransform panelRect = thankYouPanel.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = thankYouPanel.GetComponent<CanvasGroup>();

            float elapsedTime = 0f;

            while (elapsedTime < animationDuration)
            {
                elapsedTime += Time.unscaledDeltaTime;
                float normalizedTime = elapsedTime / animationDuration;

                float curveValue = scaleCurve.Evaluate(1f - normalizedTime);
                float currentScale = Mathf.Lerp(initialScale, 1f, curveValue);

                panelRect.localScale = Vector3.one * currentScale;
                canvasGroup.alpha = Mathf.Lerp(1f, 0f, normalizedTime);

                yield return null;
            }

            panelRect.localScale = Vector3.one * initialScale;
            canvasGroup.alpha = 0f;
            thankYouPanel.SetActive(false);
        }

        UpdatePurchaseButton();
    }

    void UpdatePurchaseButton()
    {
        if (purchaseButton != null)
            purchaseButton.interactable = false;

        if (purchaseButtonText != null)
            purchaseButtonText.text = "구매 완료";
    }

    public IEnumerator HideAllPanelsWithAnimation()
    {
        GameObject activePanel = null;

        if (firstGameOverPanel != null && firstGameOverPanel.activeSelf)
            activePanel = firstGameOverPanel;
        else if (secondGameOverPanel != null && secondGameOverPanel.activeSelf)
            activePanel = secondGameOverPanel;
        else if (thankYouPanel != null && thankYouPanel.activeSelf)
            activePanel = thankYouPanel;

        if (activePanel != null)
        {
            RectTransform panelRect = activePanel.GetComponent<RectTransform>();
            CanvasGroup canvasGroup = activePanel.GetComponent<CanvasGroup>();

            if (panelRect != null && canvasGroup != null)
            {
                float elapsed = 0f;

                while (elapsed < animationDuration)
                {
                    elapsed += Time.unscaledDeltaTime;
                    float t = elapsed / animationDuration;
                    float curveValue = scaleCurve.Evaluate(t);

                    panelRect.localScale = Vector3.Lerp(Vector3.one, Vector3.one * initialScale, curveValue);
                    canvasGroup.alpha = Mathf.Lerp(1f, 0f, curveValue);

                    yield return null;
                }

                panelRect.localScale = Vector3.one * initialScale;
                canvasGroup.alpha = 0f;
            }
        }

        if (firstGameOverPanel != null) firstGameOverPanel.SetActive(false);
        if (secondGameOverPanel != null) secondGameOverPanel.SetActive(false);
        if (thankYouPanel != null) thankYouPanel.SetActive(false);
    }

    public void HideAllPanels()
    {
        if (firstGameOverPanel != null) firstGameOverPanel.SetActive(false);
        if (secondGameOverPanel != null) secondGameOverPanel.SetActive(false);
        if (thankYouPanel != null) thankYouPanel.SetActive(false);
    }
}