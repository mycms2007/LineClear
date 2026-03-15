using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance;

    [Header("Fade Settings")]
    public Image blackPanel;
    public float fadeOutDuration = 1f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        if (blackPanel != null)
            blackPanel.gameObject.SetActive(false);
    }

    public void FadeOutAndLoadScene(string sceneName)
    {
        StartCoroutine(FadeOutCoroutine(sceneName));
    }

    IEnumerator FadeOutCoroutine(string sceneName)
    {
        if (blackPanel == null)
        {
            SceneManager.LoadScene(sceneName);
            yield break;
        }

        blackPanel.gameObject.SetActive(true);
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = elapsed / fadeOutDuration;
            blackPanel.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        blackPanel.color = Color.black;
        SceneManager.LoadScene(sceneName);
    }
}