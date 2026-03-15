using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeInController : MonoBehaviour
{
    public Image blackPanel;
    public float fadeDuration = 1.5f;

    void Start()
    {
        if (blackPanel == null) return;

        if (!blackPanel.gameObject.activeSelf)
            blackPanel.gameObject.SetActive(true);

        blackPanel.color = Color.black;
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = 1f - (elapsed / fadeDuration);
            blackPanel.color = new Color(0, 0, 0, alpha);
            yield return null;
        }
        blackPanel.color = new Color(0, 0, 0, 0);
        blackPanel.gameObject.SetActive(false);
    }
}