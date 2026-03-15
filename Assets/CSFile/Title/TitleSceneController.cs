using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections;

public class TitleSceneController : MonoBehaviour
{
    public string nextSceneName = "LobbyScene";
    public Image blackPanel;
    public float fadeOutDuration = 1f;

    [Header("사운드")]
    public AudioClip clickSound;
    public float soundFadeOutDuration = 0.5f;
    private AudioSource audioSource;

    bool isTransitioning;
    PanelManager panelManager;

    void Awake()
    {
        panelManager = FindObjectOfType<PanelManager>(true);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (isTransitioning) return;
        if (panelManager != null && panelManager.IsEndPanelOpen())
            return;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame ||
            Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            if (clickSound != null)
            {
                audioSource.PlayOneShot(clickSound);
            }

            StartCoroutine(FadeOutAndLoadScene());
        }
    }

    IEnumerator FadeOutAndLoadScene()
    {
        isTransitioning = true;

        // ⭐ 사운드 페이드아웃 시작
        if (audioSource.isPlaying)
        {
            StartCoroutine(FadeOutSound());
        }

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

        SceneManager.LoadScene(nextSceneName);
    }

    // ⭐ 사운드 페이드아웃 코루틴
    IEnumerator FadeOutSound()
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < soundFadeOutDuration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / soundFadeOutDuration);
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
    }
}