using UnityEngine;
using TMPro;
using System;
using System.Collections;

public class DailyScoreManager : MonoBehaviour
{
    public static DailyScoreManager Instance;

    [Header("UI")]
    public TextMeshProUGUI dailyHighScoreText;

    [Header("테스트 모드")]
    public bool testMode = false;
    public int testDayOffset = 0; // 0=오늘, 1=내일, -1=어제

    [Header("날짜 체크 주기")]
    public float dateCheckInterval = 60f; // 60초마다 체크

    private int todayHighScore = 0;
    private string lastPlayDate = "";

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

    // 테스트 모드 지원하는 날짜 가져오기
    string GetCurrentDate()
    {
        DateTime dateTime = DateTime.Now;

        if (testMode)
            dateTime = dateTime.AddDays(testDayOffset);

        return dateTime.ToString("yyyy-MM-dd");
    }

    void Start()
    {
        LoadDailyScore();
        UpdateUI();
        StartCoroutine(PeriodicDateCheck());
    }

    // 주기적으로 날짜 체크 (자정 넘김 대응)
    IEnumerator PeriodicDateCheck()
    {
        while (true)
        {
            yield return new WaitForSeconds(dateCheckInterval);

            string currentDate = GetCurrentDate();

            // 날짜가 바뀌었는지 체크
            if (lastPlayDate != currentDate)
            {
                todayHighScore = 0;
                lastPlayDate = currentDate;
                SaveDailyScore();
                UpdateUI();

                // 날짜 변경 패널 표시
                if (DayChangeManager.Instance != null)
                    DayChangeManager.Instance.ShowDayChangePanel();
            }
        }
    }

    // 데이터 로드 및 날짜 체크
    void LoadDailyScore()
    {
        todayHighScore = PlayerPrefs.GetInt("TodayHighScore", 0);
        lastPlayDate = PlayerPrefs.GetString("LastPlayDate", "");

        string today = GetCurrentDate();

        // 날짜가 바뀌었으면 초기화
        if (lastPlayDate != today)
        {
            todayHighScore = 0;
            lastPlayDate = today;
            SaveDailyScore();
        }
    }

    void SaveDailyScore()
    {
        PlayerPrefs.SetInt("TodayHighScore", todayHighScore);
        PlayerPrefs.SetString("LastPlayDate", lastPlayDate);
        PlayerPrefs.Save();
    }

    // 게임 종료 시 점수 체크
    public void CheckAndUpdateHighScore(int finalScore)
    {
        // 날짜 체크 (게임 중 자정 넘은 경우 대비)
        string today = GetCurrentDate();

        if (lastPlayDate != today)
        {
            todayHighScore = 0;
            lastPlayDate = today;
        }

        // 최고점수 갱신 체크
        if (finalScore > todayHighScore)
        {
            todayHighScore = finalScore;
            SaveDailyScore();
        }
    }

    public void UpdateUI()
    {
        if (dailyHighScoreText != null)
            dailyHighScoreText.text = todayHighScore.ToString();
    }

    // 로비씬에서 UI 참조 재연결
    public void RefreshUI()
    {
        LoadDailyScore();

        if (dailyHighScoreText == null)
        {
            GameObject parentObj = GameObject.Find("TodayHighTitle");
            if (parentObj != null)
            {
                Transform scoreTextTransform = parentObj.transform.Find("ScoreText");
                if (scoreTextTransform != null)
                    dailyHighScoreText = scoreTextTransform.GetComponent<TextMeshProUGUI>();
                else
                    return;
            }
            else
            {
                return;
            }
        }

        dailyHighScoreText.text = todayHighScore.ToString();
        UpdateUI();
    }

    public int GetTodayHighScore()
    {
        return todayHighScore;
    }

    [ContextMenu("테스트: 최고점수 1000으로 설정")]
    void TestSetHighScore1000()
    {
        CheckAndUpdateHighScore(1000);
        UpdateUI();
    }

    [ContextMenu("테스트: 최고점수 5000으로 설정")]
    void TestSetHighScore5000()
    {
        CheckAndUpdateHighScore(5000);
        UpdateUI();
    }

    [ContextMenu("테스트: 최고점수 초기화")]
    void TestResetHighScore()
    {
        todayHighScore = 0;
        SaveDailyScore();
        UpdateUI();
    }

    [ContextMenu("테스트: 날짜 강제 변경 (어제로)")]
    void TestChangeDateToYesterday()
    {
        string yesterday = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
        lastPlayDate = yesterday;
        PlayerPrefs.SetString("LastPlayDate", yesterday);
        PlayerPrefs.Save();
    }
}