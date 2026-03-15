using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("튜토리얼 패널들")]
    public GameObject[] tutorialPanels;

    private int currentIndex = 0;

    void OnEnable()
    {
        ResetTutorial();
    }

    void OnDisable()
    {
        currentIndex = 0;
    }

    void Start()
    {
        ResetTutorial();
    }

    public void NextPanel()
    {
        if (currentIndex >= tutorialPanels.Length - 1)
        {
            gameObject.SetActive(false);
            return;
        }

        currentIndex++;
        ShowPanel(currentIndex);
    }

    void ShowPanel(int index)
    {
        for (int i = 0; i < tutorialPanels.Length; i++)
            tutorialPanels[i].SetActive(false);

        tutorialPanels[index].SetActive(true);
    }

    void ResetTutorial()
    {
        currentIndex = 0;

        // CloseUIButton 닫기 애니메이션이 CanvasGroup을 건드리므로 복구
        var cg = GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.interactable = true;
            cg.blocksRaycasts = true;
            cg.alpha = 1f;
        }

        ShowPanel(0);
    }
}