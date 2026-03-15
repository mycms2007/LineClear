using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FeverAuraEffect : MonoBehaviour
{
    public static FeverAuraEffect Instance;

    [Header("오라 이미지")]
    public Image auraImage;

    [Header("Shader Material")]
    public Material auraMaterial;

    [Header("애니메이션 프레임")]
    public Sprite[] auraFrames;

    [Header("애니메이션 설정")]
    [Range(0.01f, 0.3f)]
    public float frameRate = 0.05f;

    [Header("색상 설정")]
    public Color topColor = new Color(1f, 0.3f, 0.3f, 0f);
    public Color bottomColor = new Color(1f, 0.8f, 0.2f, 1f);

    [Header("일렁임 설정 (12시 방향)")]
    [Range(0.5f, 10f)]
    public float waveSpeed = 3f;
    [Range(0f, 1f)]
    public float waveAmount = 0.4f;
    [Range(1f, 30f)]
    public float waveFrequency = 8f;

    [Header("블러/퍼짐 설정")]
    [Range(0f, 0.2f)]
    public float blurAmount = 0.08f;
    [Range(0f, 5f)]
    public float glowIntensity = 2.5f;
    [Range(0f, 1f)]
    public float edgeSoftness = 0.8f;

    [Header("가장자리 페이드 설정")]
    [Range(0f, 3f)]
    public float edgeFadeDistance = 0.3f;
    [Range(0f, 10f)]
    public float edgeFadePower = 0.1f;

    [Header("페이드 설정")]
    [Range(0.1f, 2f)]
    public float fadeInDuration = 0.5f;
    [Range(0.1f, 2f)]
    public float fadeOutDuration = 0.3f;
    [Range(0f, 1f)]
    public float maxAlpha = 0.8f;

    [Header("Aura를 가릴 패널들")]
    public GameObject[] blockingPanels;

    private bool isActive = false;
    private Coroutine fadeCoroutine;
    private Coroutine animationCoroutine;
    private Material materialInstance;
    private int currentFrame = 0;

    private bool isPanelBlocking = false;
    private bool wasFeverActive = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        if (auraImage != null && auraMaterial != null)
        {
            materialInstance = new Material(auraMaterial);
            auraImage.material = materialInstance;
            auraImage.gameObject.SetActive(false);
            UpdateShaderProperties();
        }
    }

    void Update()
    {
        if (isActive && materialInstance != null)
            UpdateShaderProperties();

        CheckPanelStatus();
    }

    void CheckPanelStatus()
    {
        if (blockingPanels == null || blockingPanels.Length == 0)
            return;

        bool anyPanelActive = false;

        foreach (GameObject panel in blockingPanels)
        {
            if (panel != null && panel.activeSelf)
            {
                anyPanelActive = true;
                break;
            }
        }

        if (anyPanelActive && !isPanelBlocking)
            OnPanelOpened();
        else if (!anyPanelActive && isPanelBlocking)
            OnPanelClosed();
    }

    void UpdateShaderProperties()
    {
        if (materialInstance == null) return;

        materialInstance.SetColor("_TopColor", topColor);
        materialInstance.SetColor("_BottomColor", bottomColor);
        materialInstance.SetFloat("_WaveSpeed", waveSpeed);
        materialInstance.SetFloat("_WaveAmount", waveAmount);
        materialInstance.SetFloat("_WaveFrequency", waveFrequency);
        materialInstance.SetFloat("_BlurAmount", blurAmount);
        materialInstance.SetFloat("_GlowIntensity", glowIntensity);
        materialInstance.SetFloat("_EdgeSoftness", edgeSoftness);
        materialInstance.SetFloat("_EdgeFadeDistance", edgeFadeDistance);
        materialInstance.SetFloat("_EdgeFadePower", edgeFadePower);
    }

    public void StartAura()
    {
        if (auraImage == null || auraFrames == null || auraFrames.Length == 0)
            return;

        if (isActive) return;

        isActive = true;

        if (animationCoroutine != null) StopCoroutine(animationCoroutine);
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);

        animationCoroutine = StartCoroutine(PlayFrameAnimation());

        if (!isPanelBlocking)
            fadeCoroutine = StartCoroutine(FadeInAura());
    }

    public void StopAura()
    {
        if (auraImage == null) return;
        if (!isActive) return;

        isActive = false;
        isPanelBlocking = false;
        wasFeverActive = false;

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeOutAura());
    }

    void OnPanelOpened()
    {
        wasFeverActive = isActive;

        if (isActive)
        {
            isPanelBlocking = true;
            HideAuraTemporarily();
        }
    }

    void OnPanelClosed()
    {
        if (wasFeverActive && isPanelBlocking)
            ShowAuraAgain();

        isPanelBlocking = false;
        wasFeverActive = false;
    }

    void HideAuraTemporarily()
    {
        if (auraImage != null)
            auraImage.gameObject.SetActive(false);
    }

    void ShowAuraAgain()
    {
        if (auraImage != null && isActive)
            auraImage.gameObject.SetActive(true);
    }

    IEnumerator PlayFrameAnimation()
    {
        currentFrame = 0;

        if (auraFrames[0] != null)
        {
            auraImage.sprite = auraFrames[0];
            if (materialInstance != null)
                materialInstance.SetTexture("_MainTex", auraFrames[0].texture);
        }

        while (isActive)
        {
            yield return new WaitForSeconds(frameRate);

            int nextFrame = currentFrame + 1;

            if (nextFrame >= auraFrames.Length)
                nextFrame = 0;

            if (auraFrames[nextFrame] != null)
            {
                auraImage.sprite = auraFrames[nextFrame];
                if (materialInstance != null)
                    materialInstance.SetTexture("_MainTex", auraFrames[nextFrame].texture);
            }

            currentFrame = nextFrame;
        }
    }

    IEnumerator FadeInAura()
    {
        auraImage.gameObject.SetActive(true);
        SetAuraAlpha(0f);

        float elapsed = 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeInDuration;
            float alpha = 1f - (1f - t) * (1f - t);
            SetAuraAlpha(alpha * maxAlpha);
            yield return null;
        }

        SetAuraAlpha(maxAlpha);
        fadeCoroutine = null;
    }

    IEnumerator FadeOutAura()
    {
        float startAlpha = GetCurrentAlpha();
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeOutDuration;
            float alpha = Mathf.Lerp(startAlpha, 0f, t * t);
            SetAuraAlpha(alpha);
            yield return null;
        }

        SetAuraAlpha(0f);
        auraImage.gameObject.SetActive(false);

        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        fadeCoroutine = null;
    }

    void SetAuraAlpha(float alpha)
    {
        if (auraImage == null) return;
        Color color = auraImage.color;
        color.a = Mathf.Clamp01(alpha);
        auraImage.color = color;
    }

    float GetCurrentAlpha()
    {
        if (auraImage == null) return 0f;
        return auraImage.color.a;
    }

    public void ForceReset()
    {
        if (animationCoroutine != null) StopCoroutine(animationCoroutine);
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);

        isActive = false;
        isPanelBlocking = false;
        wasFeverActive = false;

        if (auraImage != null)
        {
            auraImage.gameObject.SetActive(false);
            SetAuraAlpha(0f);
        }
    }
}