using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class TimerManager : MonoBehaviour
{
    [Header("UI 요소")]
    public TextMeshProUGUI timeText;
    public Image judgementGauge;

    [Header("타이머 설정")]
    public float totalTime = 180f;
    public float judgementTime = 15f;

    [Header("경고 설정")]
    public float warningTime = 5f;
    public float shakeAmount = 10f;
    public float shakeSpeed = 0.1f;
    public float cyclePauseDuration = 0.3f;

    [Header("테스트 설정")]
    public int testScore = 5000;

    private float currentTime;
    private float judgementTimer;
    private bool isRunning = false;

    private Color originalColor;
    private Color warningColor = Color.red;
    private Vector3 originalPosition;
    private bool isWarningActive = false;
    private Coroutine shakeCoroutine;

    void Start()
    {
        currentTime = totalTime;
        judgementTimer = 0f;

        if (timeText != null)
        {
            originalColor = timeText.color;
            originalPosition = timeText.rectTransform.localPosition;
        }
    }

    void Update()
    {
        if (!isRunning || !GameManager.Instance.isGameActive || GameManager.Instance.isGamePaused)
            return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            isRunning = false;
            UpdateTimeUI();
            ResetWarningEffect();
            GameManager.Instance.OnTimeUp();
            return;
        }

        UpdateTimeUI();
        CheckWarningState();

        judgementTimer += Time.deltaTime;
        UpdateJudgementGauge();

        if (judgementTimer >= judgementTime)
            judgementTimer = judgementTime;
    }

    public void StartTimer()
    {
        isRunning = true;
        judgementTimer = 0f;
    }

    public void AddTime(float seconds)
    {
        currentTime += seconds;
        UpdateTimeUI();
    }

    public void ResetJudgementTimer()
    {
        judgementTimer = 0f;
        UpdateJudgementGauge();
    }

    public int GetJudgement()
    {
        if (judgementTimer <= 5f) return 0;
        else if (judgementTimer <= 10f) return 1;
        else return 2;
    }

    void UpdateTimeUI()
    {
        float displayTime = Mathf.Max(0f, currentTime);
        int minutes = Mathf.FloorToInt(displayTime / 60f);
        int seconds = Mathf.FloorToInt(displayTime % 60f);
        timeText.text = string.Format("{0}:{1:00}", minutes, seconds);
    }

    void CheckWarningState()
    {
        if (timeText == null) return;

        bool shouldWarn = currentTime <= warningTime && currentTime > 0;

        if (shouldWarn && !isWarningActive)
        {
            isWarningActive = true;
            timeText.color = warningColor;

            if (shakeCoroutine != null)
                StopCoroutine(shakeCoroutine);
            shakeCoroutine = StartCoroutine(ShakeAnimation());
        }
        else if (!shouldWarn && isWarningActive)
        {
            ResetWarningEffect();
        }
    }

    IEnumerator ShakeAnimation()
    {
        while (isWarningActive)
        {
            yield return StartCoroutine(MoveToPosition(originalPosition + new Vector3(-shakeAmount, 0f, 0f), shakeSpeed));
            yield return StartCoroutine(MoveToPosition(originalPosition, shakeSpeed));
            yield return StartCoroutine(MoveToPosition(originalPosition + new Vector3(shakeAmount, 0f, 0f), shakeSpeed));
            yield return StartCoroutine(MoveToPosition(originalPosition, shakeSpeed));

            yield return new WaitForSecondsRealtime(cyclePauseDuration);
        }

        yield return StartCoroutine(MoveToPosition(originalPosition, shakeSpeed));
    }

    IEnumerator MoveToPosition(Vector3 targetPosition, float duration)
    {
        Vector3 startPosition = timeText.rectTransform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / duration;
            timeText.rectTransform.localPosition = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        timeText.rectTransform.localPosition = targetPosition;
    }

    void ResetWarningEffect()
    {
        if (timeText == null) return;

        isWarningActive = false;

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeCoroutine = null;
        }

        timeText.color = originalColor;
        timeText.rectTransform.localPosition = originalPosition;
    }

    void UpdateJudgementGauge()
    {
        float fillAmount = judgementTimer / judgementTime;
        judgementGauge.fillAmount = fillAmount;

        if (judgementTimer <= 5f)
            judgementGauge.color = Color.green;
        else if (judgementTimer <= 10f)
            judgementGauge.color = Color.yellow;
        else
            judgementGauge.color = Color.red;
    }

    [ContextMenu("테스트: 타이머 10초로 설정")]
    public void TestSetTimer10() { currentTime = 10f; UpdateTimeUI(); }

    [ContextMenu("테스트: 타이머 5초로 설정")]
    public void TestSetTimer5() { currentTime = 5f; UpdateTimeUI(); }

    [ContextMenu("테스트: 타이머 1초로 설정")]
    public void TestSetTimer1() { currentTime = 1f; UpdateTimeUI(); }

    [ContextMenu("테스트: 즉시 게임오버 (현재 점수)")]
    public void TestForceGameOverWithCurrentScore()
    {
        currentTime = 0f;
        isRunning = false;
        UpdateTimeUI();
        ResetWarningEffect();
        GameManager.Instance.OnTimeUp();
    }

    [ContextMenu("테스트: 즉시 게임오버 (테스트 점수)")]
    public void TestForceGameOverWithTestScore()
    {
        if (GameManager.Instance.scoreManager != null)
            GameManager.Instance.scoreManager.SetScore(testScore);

        currentTime = 0f;
        isRunning = false;
        UpdateTimeUI();
        ResetWarningEffect();
        GameManager.Instance.OnTimeUp();
    }

    [ContextMenu("테스트: +30초 추가")]
    public void TestAdd30Seconds() { AddTime(30f); }
}