using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameUIManager : MonoBehaviour
{
    [Header("일시정지")]
    public GameObject pauseMenu;
    public Button pauseButton;
    public Button resumeButton;

    [Header("광고 제안")]
    public GameObject adOfferPanel;
    public Button watchAdButton;
    public Button declineAdButton;

    [Header("보너스 메시지")]
    public GameObject bonusMessagePanel;
    public TextMeshProUGUI bonusMessageText;

    [Header("피버 모드 UI")]
    public GameObject feverModeEffect;

    void Start()
    {
        if (pauseButton != null)
            pauseButton.onClick.AddListener(OnPauseClicked);
        if (resumeButton != null)
            resumeButton.onClick.AddListener(OnResumeClicked);
        if (watchAdButton != null)
            watchAdButton.onClick.AddListener(OnWatchAdClicked);
        if (declineAdButton != null)
            declineAdButton.onClick.AddListener(OnDeclineAdClicked);

        if (pauseMenu != null)
            pauseMenu.SetActive(false);
        if (adOfferPanel != null)
            adOfferPanel.SetActive(false);
        if (bonusMessagePanel != null)
            bonusMessagePanel.SetActive(false);
        if (feverModeEffect != null)
            feverModeEffect.SetActive(false);
    }

    void OnPauseClicked() { GameManager.Instance.PauseGame(); }
    void OnResumeClicked() { GameManager.Instance.ResumeGame(); }
    void OnWatchAdClicked() { GameManager.Instance.OnAdWatched(); }
    void OnDeclineAdClicked() { GameManager.Instance.OnAdDeclined(); }

    public void ShowPauseMenu()
    {
        if (pauseMenu != null)
            pauseMenu.SetActive(true);
    }

    public void HidePauseMenu()
    {
        if (pauseMenu != null)
            pauseMenu.SetActive(false);
    }

    public void ShowAdOfferPanel()
    {
        if (adOfferPanel != null)
            adOfferPanel.SetActive(true);
    }

    public void HideAdOfferPanel()
    {
        if (adOfferPanel != null)
            adOfferPanel.SetActive(false);
    }

    public void ShowBonusMessage(string message)
    {
        if (bonusMessagePanel != null && bonusMessageText != null)
            StartCoroutine(BonusMessageRoutine(message));
    }

    IEnumerator BonusMessageRoutine(string message)
    {
        bonusMessageText.text = message;
        bonusMessagePanel.SetActive(true);
        yield return new WaitForSeconds(2f);
        bonusMessagePanel.SetActive(false);
    }

    public void ShowFeverModeUI(bool show)
    {
        if (feverModeEffect != null)
            feverModeEffect.SetActive(show);
    }
}