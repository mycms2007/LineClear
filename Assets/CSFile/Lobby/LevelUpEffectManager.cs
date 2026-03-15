using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class LevelUpEffectManager : MonoBehaviour
{
    public static LevelUpEffectManager Instance;

    [Header("축하 UI")]
    public GameObject levelUpUI;
    public GameObject evolutionUI;
    public GameObject endLevelUI;

    [Header("애니메이션 설정")]
    public float popDuration = 0.3f;
    public float holdDuration = 1.5f;
    public float shrinkDuration = 0.3f;
    public float maxScale = 1.2f;

    [Header("효과음 설정")]
    public AudioClip levelUpSFX;
    public AudioClip evolutionSFX;
    public AudioClip endLevelSFX;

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

    void Start()
    {
        if (levelUpUI != null) levelUpUI.SetActive(false);
        if (evolutionUI != null) evolutionUI.SetActive(false);
        if (endLevelUI != null) endLevelUI.SetActive(false);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "LobbyScene")
            StartCoroutine(ReconnectUIReferences());
    }

    IEnumerator ReconnectUIReferences()
    {
        yield return null;

        GameObject panelsObj = GameObject.Find("Panels");
        if (panelsObj != null)
        {
            Transform levelUpTransform = panelsObj.transform.Find("LevelUp");
            if (levelUpTransform != null)
            {
                levelUpUI = levelUpTransform.gameObject;
                levelUpUI.SetActive(false);
            }

            Transform evolutionTransform = panelsObj.transform.Find("Evolution");
            if (evolutionTransform != null)
            {
                evolutionUI = evolutionTransform.gameObject;
                evolutionUI.SetActive(false);
            }

            Transform endLevelTransform = panelsObj.transform.Find("EndLevel");
            if (endLevelTransform != null)
            {
                endLevelUI = endLevelTransform.gameObject;
                endLevelUI.SetActive(false);
            }
        }
    }

    [ContextMenu("테스트: 레벨업 연출")]
    void TestLevelUp() => ShowLevelUpEffect();

    [ContextMenu("테스트: 진화 연출")]
    void TestEvolution() => ShowEvolutionEffect();

    [ContextMenu("테스트: 만렙 연출")]
    void TestEndLevel() => ShowEndLevelEffect();

    public void ShowLevelUpEffect()
    {
        if (levelUpSFX != null && SFXManager.Instance != null)
            SFXManager.Instance.PlayOneShot(levelUpSFX);

        if (levelUpUI != null)
            StartCoroutine(PopEffect(levelUpUI));
    }

    public void ShowEvolutionEffect()
    {
        if (evolutionSFX != null && SFXManager.Instance != null)
            SFXManager.Instance.PlayOneShot(evolutionSFX);

        if (evolutionUI != null)
            StartCoroutine(PopEffect(evolutionUI));
    }

    public void ShowEndLevelEffect()
    {
        if (endLevelSFX != null && SFXManager.Instance != null)
            SFXManager.Instance.PlayOneShot(endLevelSFX);

        if (endLevelUI != null)
            StartCoroutine(PopEffect(endLevelUI));
    }

    IEnumerator PopEffect(GameObject ui)
    {
        ui.SetActive(true);
        RectTransform rect = ui.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = ui.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = ui.AddComponent<CanvasGroup>();

        canvasGroup.alpha = 1f;
        rect.localScale = Vector3.zero;

        // 크기 0 → maxScale
        float elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / popDuration;
            rect.localScale = Vector3.one * Mathf.Lerp(0f, maxScale, t);
            yield return null;
        }

        rect.localScale = Vector3.one * maxScale;

        // 유지
        yield return new WaitForSecondsRealtime(holdDuration);

        // maxScale → 0 + 페이드아웃
        elapsed = 0f;
        while (elapsed < shrinkDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / shrinkDuration;
            rect.localScale = Vector3.one * Mathf.Lerp(maxScale, 0f, t);
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        rect.localScale = Vector3.zero;
        canvasGroup.alpha = 1f;
        ui.SetActive(false);
    }
}