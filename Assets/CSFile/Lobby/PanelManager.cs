using System.Collections.Generic;
using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [Header("ESC로 닫을 수 있는 패널들")]
    [SerializeField] private List<GameObject> closablePanels = new();

    [Header("인게임/공용 Dim")]
    [SerializeField] private GameObject dimBackground;

    [Header("End Panel (일시정지/종료)")]
    [SerializeField] private GameObject endPanel;

    // EndPanel 열기 전 일시정지 상태 기억
    private bool wasGamePausedBeforeEndPanel = false;

    public bool HasOpenClosablePanels()
    {
        foreach (var panel in closablePanels)
            if (panel != null && panel.activeSelf)
                return true;
        return false;
    }

    public void CloseAllClosablePanels()
    {
        foreach (var panel in closablePanels)
        {
            if (panel == null || !panel.activeSelf) continue;

            // 1) HowtoPlay 전용 애니메이션
            var howtoAnim = panel.GetComponent<HowtoPlayCloseAnimation>();
            if (howtoAnim != null)
            {
                howtoAnim.CloseWithAnimation();
                StartCoroutine(DeactivateAfterAnimation(panel, howtoAnim.animationDuration));
                continue;
            }

            // 2) 일반 패널 애니메이션
            var closeUI = panel.GetComponentInChildren<CloseUIButton>(true);
            if (closeUI != null && closeUI.gameObject.activeInHierarchy)
            {
                closeUI.CloseFromManager();
                continue;
            }

            // 3) 즉시 닫기
            panel.SetActive(false);
        }

        if (dimBackground != null)
            dimBackground.SetActive(false);
    }

    System.Collections.IEnumerator DeactivateAfterAnimation(GameObject panel, float duration)
    {
        yield return new WaitForSecondsRealtime(duration);
        panel.SetActive(false);
    }

    public void OpenEndPanel()
    {
        CloseAllClosablePanels();

        if (GameManager.Instance != null)
        {
            wasGamePausedBeforeEndPanel = GameManager.Instance.isGamePaused;
            GameManager.Instance.isGamePaused = true;
            Time.timeScale = 0f;
        }

        if (dimBackground != null)
            dimBackground.SetActive(true);

        if (endPanel != null)
        {
            endPanel.SetActive(true);

            var anim = endPanel.GetComponent<HowtoPlayCloseAnimation>();
            if (anim != null)
                anim.OpenWithAnimation();
        }
    }

    public void CloseEndPanel()
    {
        if (endPanel == null) return;

        // 인게임씬이고 timeScale=0이면 즉시 닫기 (코루틴 애니메이션 불가)
        bool isIngameAndPaused = (GameManager.Instance != null && Time.timeScale == 0f);

        if (isIngameAndPaused)
        {
            var cg = endPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.alpha = 0f;
                cg.interactable = false;
                cg.blocksRaycasts = false;
            }
            endPanel.SetActive(false);
        }
        else
        {
            var anim = endPanel.GetComponent<HowtoPlayCloseAnimation>();
            if (anim != null)
            {
                anim.CloseWithAnimation();
                StartCoroutine(DeactivateAfterAnimation(endPanel, anim.animationDuration));
            }
            else
            {
                endPanel.SetActive(false);
            }
        }

        if (dimBackground != null)
            dimBackground.SetActive(false);

        // 이전 일시정지 상태로 복원
        if (GameManager.Instance != null)
        {
            GameManager.Instance.isGamePaused = wasGamePausedBeforeEndPanel;
            Time.timeScale = wasGamePausedBeforeEndPanel ? 0f : 1f;
        }
    }

    public bool IsEndPanelOpen()
    {
        return endPanel != null && endPanel.activeInHierarchy;
    }
}