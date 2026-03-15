using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class GameStartButton : MonoBehaviour
{
    public string nextSceneName = "IngameScene";
    public Image blackPanel;
    public float fadeOutDuration = 1f;

    private bool isTransitioning = false;
    private Button button;

    void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        if (!isTransitioning)
            StartCoroutine(FadeOutAndLoadScene());
    }

    IEnumerator FadeOutAndLoadScene()
    {
        isTransitioning = true;

        // FadeInController와 충돌 방지
        FadeInController fadeInController = blackPanel.GetComponent<FadeInController>();
        if (fadeInController != null)
            fadeInController.enabled = false;

        blackPanel.gameObject.SetActive(true);

        float elapsed = 0f;
        Color color = blackPanel.color;
        color.a = 0f;
        blackPanel.color = color;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            color.a = elapsed / fadeOutDuration;
            blackPanel.color = color;
            yield return null;
        }

        color.a = 1f;
        blackPanel.color = color;

        SceneManager.LoadScene(nextSceneName);
    }
}