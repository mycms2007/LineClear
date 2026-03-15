using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    [Header("UI 요소")]
    public TextMeshProUGUI scoreText;
    public Image feverGaugeFill;

    [Header("점수")]
    private int currentScore = 0;

    [Header("피버 시스템")]
    private int feverGauge = 0;
    private int maxFeverGauge = 100;
    public bool isFeverMode = false;
    public float feverDuration = 20f;
    private float feverTimer = 0f;

    void Start()
    {
        UpdateScoreUI();
        UpdateFeverGauge();
    }

    void Update()
    {
        if (isFeverMode)
        {
            feverTimer -= Time.deltaTime;
            if (feverTimer <= 0)
                DeactivateFeverMode();
        }
    }

    public void AddScore(int score)
    {
        if (isFeverMode)
            currentScore += score * 3;
        else
            currentScore += score;

        UpdateScoreUI();
    }

    public void AddFeverGauge(int amount)
    {
        feverGauge += amount;
        if (feverGauge >= maxFeverGauge)
            feverGauge = maxFeverGauge;

        UpdateFeverGauge();
    }

    public void ActivateFeverMode()
    {
        if (isFeverMode) return;

        isFeverMode = true;
        feverTimer = feverDuration;
        feverGauge = 0;
        UpdateFeverGauge();
        GameManager.Instance.uiManager.ShowFeverModeUI(true);
    }

    void DeactivateFeverMode()
    {
        isFeverMode = false;
        feverTimer = 0f;
        GameManager.Instance.uiManager.ShowFeverModeUI(false);
    }

    public void DoubleScore()
    {
        currentScore *= 2;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        scoreText.text = currentScore.ToString();
    }

    void UpdateFeverGauge()
    {
        float fillAmount = (float)feverGauge / maxFeverGauge;
        feverGaugeFill.fillAmount = fillAmount;

        if (feverGauge >= maxFeverGauge)
            feverGaugeFill.color = Color.yellow;
        else
            feverGaugeFill.color = Color.red;
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }

    public void SetScore(int score)
    {
        currentScore = score;
        UpdateScoreUI();
    }
}