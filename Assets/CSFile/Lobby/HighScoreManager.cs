using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class ScoreRecord
{
    public string date;
    public int score;

    public ScoreRecord(string date, int score)
    {
        this.date = date;
        this.score = score;
    }
}

public class HighScoreManager : MonoBehaviour
{
    public static HighScoreManager Instance;

    private List<ScoreRecord> topScores = new List<ScoreRecord>();
    private const int MAX_RECORDS = 5;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadTopScores();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start() { }

    public void CheckAndSave(int finalScore)
    {
        string dateStr = DateTime.Now.ToString("yyyy년 MM월 dd일");
        ScoreRecord newRecord = new ScoreRecord(dateStr, finalScore);

        topScores.Add(newRecord);
        topScores = topScores.OrderByDescending(r => r.score).ToList();

        if (topScores.Count > MAX_RECORDS)
            topScores = topScores.Take(MAX_RECORDS).ToList();

        SaveTopScores();
    }

    public List<ScoreRecord> GetTopScores()
    {
        return topScores;
    }

    void SaveTopScores()
    {
        for (int i = 0; i < MAX_RECORDS; i++)
        {
            if (i < topScores.Count)
            {
                PlayerPrefs.SetString($"TopScore_{i}_Date", topScores[i].date);
                PlayerPrefs.SetInt($"TopScore_{i}_Score", topScores[i].score);
            }
            else
            {
                PlayerPrefs.SetString($"TopScore_{i}_Date", "");
                PlayerPrefs.SetInt($"TopScore_{i}_Score", 0);
            }
        }
        PlayerPrefs.Save();
    }

    void LoadTopScores()
    {
        topScores.Clear();
        for (int i = 0; i < MAX_RECORDS; i++)
        {
            string date = PlayerPrefs.GetString($"TopScore_{i}_Date", "");
            int score = PlayerPrefs.GetInt($"TopScore_{i}_Score", 0);

            if (!string.IsNullOrEmpty(date) && score > 0)
                topScores.Add(new ScoreRecord(date, score));
        }
    }

    [ContextMenu("테스트: 더미 데이터 추가")]
    void AddTestData()
    {
        topScores.Clear();
        topScores.Add(new ScoreRecord("2026년 01월 10일", 50000));
        topScores.Add(new ScoreRecord("2026년 01월 09일", 45000));
        topScores.Add(new ScoreRecord("2026년 01월 08일", 40000));
        topScores.Add(new ScoreRecord("2026년 01월 07일", 35000));
        topScores.Add(new ScoreRecord("2026년 01월 06일", 30000));
        SaveTopScores();
    }

    [ContextMenu("테스트: 점수 기록 초기화")]
    void ResetTopScores()
    {
        topScores.Clear();
        SaveTopScores();
    }
}