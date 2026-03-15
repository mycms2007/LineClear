using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ScoreRecordUI : MonoBehaviour
{
    [Header("점수 기록 텍스트들 (1st ~ 5th)")]
    public TextMeshProUGUI[] scoreTexts = new TextMeshProUGUI[5];

    [Header("기록 없음 텍스트들 (1st ~ 5th)")]
    public TextMeshProUGUI[] emptyTexts = new TextMeshProUGUI[5];

    void OnEnable()
    {
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (HighScoreManager.Instance == null) return;

        List<ScoreRecord> topScores = HighScoreManager.Instance.GetTopScores();

        for (int i = 0; i < 5; i++)
        {
            if (i < topScores.Count)
            {
                if (scoreTexts[i] != null)
                {
                    scoreTexts[i].gameObject.SetActive(true);
                    scoreTexts[i].text = $"{topScores[i].date}\n획득 점수 : {topScores[i].score}";
                }
                if (emptyTexts[i] != null)
                    emptyTexts[i].gameObject.SetActive(false);
            }
            else
            {
                if (scoreTexts[i] != null)
                    scoreTexts[i].gameObject.SetActive(false);

                if (emptyTexts[i] != null)
                {
                    emptyTexts[i].gameObject.SetActive(true);
                    emptyTexts[i].text = "기록 없음";
                }
            }
        }
    }
}