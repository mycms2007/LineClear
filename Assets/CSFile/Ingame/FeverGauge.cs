using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FeverGauge : MonoBehaviour
{
    public static FeverGauge Instance;

    [Header("게이지 설정")]
    public Image gaugeBar;
    public float maxGauge = 100f;

    private float actualGauge = 0f;
    private float displayGauge = 0f;
    private float targetDisplayGauge = 0f;
    private bool isDisplayLerping = false;

    [Header("게이지 색상 설정")]
    public Color gaugeColorNormal = new Color(1f, 1f, 0f);
    public Color gaugeColorMax = new Color(1f, 0f, 0f);
    [Range(0.1f, 2f)]
    public float colorTransitionSpeed = 0.5f;

    [Header("게이지 애니메이션")]
    [Range(0.1f, 2f)]
    public float gaugeFillSpeed = 0.5f;

    [Header("신바람 모드 설정")]
    public float feverDuration = 10f;
    private bool isFeverMode = false;
    private float feverTimer = 0f;
    private bool isDraining = false;

    [Header("게이지 감소 설정")]
    [Range(5f, 100f)]
    public float drainSpeed = 20f;

    [Header("신바람 모드 타이포 설정")]
    [Range(0f, 2f)]
    public float feverModeTypoDelay = 0.6f;

    private bool hasShownFeverTypo = false;
    private bool isColorTransitioning = false;
    private bool isPausedForGameOver = false;

    public GameObject[] blockingPanels;
    private bool isPanelBlocking = false;
    private bool wasFeverActive = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Update()
    {
        if (isPausedForGameOver) return;

        if (isDisplayLerping && !isFeverMode)
        {
            displayGauge = Mathf.Lerp(displayGauge, targetDisplayGauge, Time.deltaTime / gaugeFillSpeed);

            if (actualGauge >= 95f && displayGauge >= 95f && !isDraining)
            {
                StartFeverMode();
                StartCoroutine(TransitionToMaxColor());
            }

            if (Mathf.Abs(displayGauge - targetDisplayGauge) < 0.1f)
            {
                displayGauge = targetDisplayGauge;
                isDisplayLerping = false;
            }

            UpdateGaugeBar();
        }

        if (isFeverMode)
        {
            feverTimer -= Time.deltaTime;
            UpdateGaugeBar();

            if (feverTimer <= 0f)
                EndFeverMode();
        }
        else if (isDraining && displayGauge > 0f)
        {
            displayGauge -= drainSpeed * Time.deltaTime;

            if (displayGauge <= 0f)
            {
                displayGauge = 0f;
                isDraining = false;
            }

            UpdateGaugeBar();
        }

        CheckPanelStatus();
    }

    public void AddGauge(float amount)
    {
        if (isFeverMode) return;

        if (isDraining)
            isDraining = false;

        actualGauge += amount;

        if (actualGauge >= maxGauge)
            actualGauge = maxGauge;

        targetDisplayGauge = actualGauge;
        isDisplayLerping = true;
    }

    void CheckPanelStatus()
    {
        if (blockingPanels == null || blockingPanels.Length == 0)
            return;

        bool anyPanelActive = false;

        foreach (GameObject panel in blockingPanels)
        {
            if (panel != null && panel.activeSelf)
            {
                anyPanelActive = true;
                break;
            }
        }

        if (anyPanelActive && !isPanelBlocking)
            OnPanelOpened();
        else if (!anyPanelActive && isPanelBlocking)
            OnPanelClosed();
    }

    void OnPanelOpened()
    {
        wasFeverActive = isFeverMode;
        if (isFeverMode)
            isPanelBlocking = true;
    }

    void OnPanelClosed()
    {
        isPanelBlocking = false;
        wasFeverActive = false;
    }

    IEnumerator TransitionToMaxColor()
    {
        isColorTransitioning = true;

        float elapsed = 0f;

        while (elapsed < colorTransitionSpeed)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / colorTransitionSpeed;

            if (gaugeBar != null)
                gaugeBar.color = Color.Lerp(gaugeColorNormal, gaugeColorMax, t);

            yield return null;
        }

        if (gaugeBar != null)
            gaugeBar.color = gaugeColorMax;

        isColorTransitioning = false;
    }

    void StartFeverMode()
    {
        if (isFeverMode) return;

        isFeverMode = true;
        feverTimer = feverDuration;

        actualGauge = maxGauge;
        displayGauge = maxGauge;
        targetDisplayGauge = maxGauge;
        isDisplayLerping = false;

        hasShownFeverTypo = false;

        if (FeverVFXManager.Instance != null)
            FeverVFXManager.Instance.StartFeverVFX();

        if (FeverAuraEffect.Instance != null)
            FeverAuraEffect.Instance.StartAura();

        if (GameManager.Instance != null && GameManager.Instance.scoreManager != null)
            GameManager.Instance.scoreManager.ActivateFeverMode();

        if (!hasShownFeverTypo)
        {
            StartCoroutine(DelayedFeverModeEffect());
            hasShownFeverTypo = true;
        }
    }

    IEnumerator DelayedFeverModeEffect()
    {
        yield return new WaitForSeconds(feverModeTypoDelay);

        if (isFeverMode && JudgementEffectManager.Instance != null)
            JudgementEffectManager.Instance.ShowFeverModeStartEffect();
    }

    void EndFeverMode()
    {
        isFeverMode = false;
        feverTimer = 0f;
        hasShownFeverTypo = false;
        actualGauge = 0f;
        isDraining = true;

        if (FeverVFXManager.Instance != null)
            FeverVFXManager.Instance.StopFeverVFX();

        if (FeverAuraEffect.Instance != null)
            FeverAuraEffect.Instance.StopAura();
    }

    public void ResetGauge()
    {
        if (!isFeverMode)
        {
            actualGauge = 0f;
            displayGauge = 0f;
            targetDisplayGauge = 0f;
            isDisplayLerping = false;
            isDraining = false;
            UpdateGaugeBar();
        }
    }

    void UpdateGaugeBar()
    {
        if (gaugeBar != null)
        {
            float fillAmount = displayGauge / maxGauge;
            gaugeBar.fillAmount = fillAmount;

            if (isColorTransitioning) return;

            if (isFeverMode)
                gaugeBar.color = gaugeColorMax;
            else if (isDraining)
                gaugeBar.color = Color.Lerp(gaugeColorNormal, gaugeColorMax, fillAmount);
            else if (fillAmount < 1.0f)
                gaugeBar.color = gaugeColorNormal;
        }
    }

    public bool IsFeverMode()
    {
        return isFeverMode;
    }

    public float GetCurrentGauge()
    {
        return actualGauge;
    }

    public float GetMaxGauge()
    {
        return maxGauge;
    }

    public void PauseGauge()
    {
        isPausedForGameOver = true;
    }

    public void ResumeGauge()
    {
        isPausedForGameOver = false;
    }
}