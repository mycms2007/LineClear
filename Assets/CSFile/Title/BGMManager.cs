using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [Header("BGM 클립")]
    public AudioClip titleBGM;
    public AudioClip lobbyBGM;
    public AudioClip inGameBGM;

    [Header("재생 설정")]
    [Tooltip("한 사이클 끝난 후 다시 재생까지 대기 시간 (초)")]
    public float loopDelay = 3f;

    [Tooltip("타이틀 씬에서 음악 시작 전 대기 시간 (초)")]
    public float titleStartDelay = 1.5f;

    [Tooltip("인게임 씬에서 음악 시작 전 대기 시간 (초)")]
    public float inGameStartDelay = 0f;

    [Header("페이드 설정")]
    [Tooltip("씬 전환 시 Fade Out 지속 시간 (초)")]
    public float fadeOutDuration = 1f;

    [Header("볼륨 설정")]
    [Range(0f, 1f)]
    public float masterVolume = 0.8f;

    private AudioSource audioSource;
    private bool isWaitingForLoop = false;
    private bool isFading = false;
    private string currentSceneName = "";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        masterVolume = PlayerPrefs.GetFloat("BGMVolume", 0.8f);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = false;
        audioSource.playOnAwake = false;
        audioSource.volume = masterVolume;

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string sceneName = scene.name;

        if (sceneName == currentSceneName)
            return;

        currentSceneName = sceneName;

        switch (sceneName)
        {
            case "TitleScene":
                PlayTitleBGM();
                break;
            case "LobbyScene":
                PlayLobbyBGM();
                break;
            case "IngameScene":
                PlayInGameBGM();
                break;
        }
    }

    void Update()
    {
        if (!audioSource.isPlaying && !isWaitingForLoop && !isFading && audioSource.clip != null)
        {
            StartCoroutine(PlayAfterDelay(loopDelay));
        }
    }

    public void PlayTitleBGM()
    {
        StartCoroutine(PlayTitleWithDelay());
    }

    public void PlayLobbyBGM()
    {
        PlayBGM(lobbyBGM);
    }

    public void PlayInGameBGM()
    {
        if (inGameStartDelay > 0f)
        {
            StartCoroutine(PlayInGameWithDelay());
        }
        else
        {
            PlayBGM(inGameBGM);
        }
    }

    IEnumerator PlayTitleWithDelay()
    {
        yield return new WaitForSeconds(titleStartDelay);
        PlayBGM(titleBGM);
    }

    IEnumerator PlayInGameWithDelay()
    {
        yield return new WaitForSeconds(inGameStartDelay);
        PlayBGM(inGameBGM);
    }

    IEnumerator PlayAfterDelay(float delay)
    {
        isWaitingForLoop = true;
        yield return new WaitForSeconds(delay);
        audioSource.volume = masterVolume;
        audioSource.Play();
        isWaitingForLoop = false;
    }

    IEnumerator FadeOut()
    {
        isFading = true;
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeOutDuration);
            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();
        audioSource.clip = null;
        isFading = false;
    }

    void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;

        StopAllCoroutines();
        isWaitingForLoop = false;
        isFading = false;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.volume = masterVolume;
        audioSource.Play();
    }

    public void FadeOutAndStop()
    {
        if (audioSource.isPlaying)
        {
            StartCoroutine(FadeOut());
        }
    }

    public void StopImmediately()
    {
        StopAllCoroutines();
        audioSource.Stop();
        audioSource.clip = null;
        isWaitingForLoop = false;
        isFading = false;
    }

    /// <summary>
    /// 마스터 볼륨 변경
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        audioSource.volume = masterVolume;
    }

    /// <summary>
    /// 현재 볼륨 가져오기
    /// </summary>
    public float GetMasterVolume()
    {
        return masterVolume;
    }
}