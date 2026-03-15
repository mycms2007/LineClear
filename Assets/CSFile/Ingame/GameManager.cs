using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("매니저 참조")]
    public GridManager gridManager;
    public TimerManager timerManager;
    public ScoreManager scoreManager;
    public GameUIManager uiManager;
    public CardSpawner cardSpawner;
    public JudgementGauge judgementGauge;
    public FeverGauge feverGauge;
    public GameOverManager gameOverManager;

    [Header("UI 참조")]
    public GameObject pausePanel;

    [Header("게임 상태")]
    public bool isGameActive = false;
    public bool isGamePaused = false;
    private bool hasWatchedAdThisGame = false;

    private float gameStartTime;
    private int finalScore;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        InitializeGame();
    }

    void InitializeGame()
    {
        isGameActive = true;
        isGamePaused = false;
        hasWatchedAdThisGame = false;
        gameStartTime = Time.time;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        cardSpawner.SelectFiveCardTypes();
        gridManager.InitializeGrid();
        timerManager.StartTimer();
        judgementGauge.StartGauge();
    }

    public void PauseGame()
    {
        isGamePaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        if (uiManager != null)
            uiManager.ShowPauseMenu();
    }

    public void ResumeGame()
    {
        isGamePaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (uiManager != null)
            uiManager.HidePauseMenu();
    }

    public void OnTimeUp()
    {
        isGameActive = false;
        isGamePaused = false;
        Time.timeScale = 1f;

        if (judgementGauge != null)
            judgementGauge.PauseGauge();

        if (feverGauge != null)
            feverGauge.PauseGauge();

        if (scoreManager == null) return;

        finalScore = scoreManager.GetCurrentScore();
        float playTime = Time.time - gameStartTime;

        bool hasRemovedAds = false;

        if (PlayerManager.Instance != null)
            hasRemovedAds = !PlayerManager.Instance.ShouldShowAd();

        if (gameOverManager == null) return;

        if (hasRemovedAds && hasWatchedAdThisGame)
            gameOverManager.ShowPurchasedSecondGameOver(finalScore);
        else if (hasRemovedAds)
            gameOverManager.ShowPurchasedGameOver(finalScore);
        else if (hasWatchedAdThisGame)
            gameOverManager.ShowSecondGameOver(finalScore);
        else
            gameOverManager.ShowFirstGameOver(finalScore);
    }

    public void OnAdWatched()
    {
        hasWatchedAdThisGame = true;
        StartCoroutine(ResumeGameAfterAd());
    }

    public void OnAdSkipped()
    {
        hasWatchedAdThisGame = true;
        StartCoroutine(ResumeGameImmediately());
    }

    IEnumerator ResumeGameAfterAd()
    {
        yield return new WaitForSeconds(1f);
        yield return StartCoroutine(ResumeGameCommon());
    }

    IEnumerator ResumeGameImmediately()
    {
        yield return StartCoroutine(ResumeGameCommon());
    }

    IEnumerator ResumeGameCommon()
    {
        if (gameOverManager != null)
            yield return StartCoroutine(gameOverManager.HideAllPanelsWithAnimation());

        timerManager.AddTime(30f);
        timerManager.StartTimer();

        if (judgementGauge != null)
            judgementGauge.ResumeGauge();

        if (feverGauge != null)
            feverGauge.ResumeGauge();

        GrantRandomBonus();

        isGameActive = true;
        Time.timeScale = 1f;
    }

    public void OnAdDeclined()
    {
        EndGame();
    }

    void GrantRandomBonus()
    {
        float random = Random.Range(0f, 100f);

        if (random < 30f)
        {
            timerManager.AddTime(10f);
            if (uiManager != null)
                uiManager.ShowBonusMessage("시간 +10초!");
        }
        else if (random < 55f)
        {
            gridManager.RemoveMinimumCards();
            scoreManager.AddScore(500);
            if (uiManager != null)
                uiManager.ShowBonusMessage("최소 패 제거 +500점!");
        }
        else if (random < 75f)
        {
            feverGauge.AddGauge(50);
            scoreManager.AddScore(300);
            if (uiManager != null)
                uiManager.ShowBonusMessage("피버 +50 +300점!");
        }
        else if (random < 90f)
        {
            feverGauge.AddGauge(100);
            scoreManager.AddScore(300);
            if (uiManager != null)
                uiManager.ShowBonusMessage("즉시 피버 +300점!");
        }
        else
        {
            scoreManager.DoubleScore();
            if (uiManager != null)
                uiManager.ShowBonusMessage("점수 2배!");
        }
    }

    void EndGame()
    {
        isGameActive = false;
        float playTime = Time.time - gameStartTime;

        if (PlayerManager.Instance != null)
            PlayerManager.Instance.AddExpFromGame(finalScore, playTime);

        if (DailyScoreManager.Instance != null)
            DailyScoreManager.Instance.CheckAndUpdateHighScore(finalScore);

        if (HighScoreManager.Instance != null)
            HighScoreManager.Instance.CheckAndSave(finalScore);

        SceneManager.LoadScene("LobbyScene");
    }

    public void ReturnToLobby()
    {
        isGameActive = false;

        float playTime = Time.time - gameStartTime;

        if (PlayerManager.Instance != null)
            PlayerManager.Instance.AddExpFromGame(finalScore, playTime);

        if (DailyScoreManager.Instance != null)
            DailyScoreManager.Instance.CheckAndUpdateHighScore(finalScore);

        if (HighScoreManager.Instance != null)
            HighScoreManager.Instance.CheckAndSave(finalScore);

        hasWatchedAdThisGame = false;
        Time.timeScale = 1f;

        if (SceneTransitionManager.Instance != null)
            SceneTransitionManager.Instance.FadeOutAndLoadScene("LobbyScene");
        else
            SceneManager.LoadScene("LobbyScene");
    }

    public void OnLineClear(int judgement)
    {
        int score = 0;
        int feverGaugeAmount = 0;

        switch (judgement)
        {
            case 0: score = 75; feverGaugeAmount = 10; break;
            case 1: score = 50; feverGaugeAmount = 8; break;
            case 2: score = 40; feverGaugeAmount = 7; break;
        }

        scoreManager.AddScore(score);
        feverGauge.AddGauge(feverGaugeAmount);

        if (JudgementEffectManager.Instance != null)
        {
            switch (judgement)
            {
                case 0: JudgementEffectManager.Instance.ShowExcellentEffect(); break;
                case 1: JudgementEffectManager.Instance.ShowGreatEffect(); break;
                case 2: JudgementEffectManager.Instance.ShowGoodEffect(); break;
            }
        }
    }
}