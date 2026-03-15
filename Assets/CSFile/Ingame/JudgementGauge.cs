using UnityEngine;
using UnityEngine.UI;

public class JudgementGauge : MonoBehaviour
{
    [Header("게이지 이미지")]
    public Image gaugeFill;

    [Header("판정 시간")]
    public float maxTime = 15f;

    [Header("색상 설정")]
    public Color excellentColor = Color.green;
    public Color goodColor = Color.blue;
    public Color okColor = Color.yellow;

    private float currentTime = 0f;
    private bool isRunning = false;
    private bool isPaused = false;

    void Update()
    {
        if (!isRunning) return;
        if (isPaused) return;

        currentTime += Time.deltaTime;

        if (currentTime >= maxTime)
            currentTime = maxTime;

        UpdateGauge();
    }

    public void StartGauge()
    {
        isRunning = true;
        currentTime = 0f;
        isPaused = false;

        if (gaugeFill != null)
            gaugeFill.color = excellentColor;

        UpdateGauge();
    }

    public void ResetGauge()
    {
        currentTime = 0f;

        if (gaugeFill != null)
            gaugeFill.color = excellentColor;

        UpdateGauge();
    }

    public void StopGauge()
    {
        isRunning = false;
    }

    public void PauseGauge()
    {
        isPaused = true;
    }

    public void ResumeGauge()
    {
        isPaused = false;
    }

    public int GetJudgement()
    {
        if (currentTime <= 5f) return 0;
        else if (currentTime <= 10f) return 1;
        else return 2;
    }

    void UpdateGauge()
    {
        if (gaugeFill == null) return;

        float fillAmount = 1f - (currentTime / maxTime);
        gaugeFill.fillAmount = fillAmount;

        if (currentTime <= 5f)
            gaugeFill.color = excellentColor;
        else if (currentTime <= 10f)
            gaugeFill.color = goodColor;
        else
            gaugeFill.color = okColor;
    }
}