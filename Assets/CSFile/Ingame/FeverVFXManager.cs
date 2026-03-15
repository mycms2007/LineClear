using UnityEngine;
using System.Collections;

public class FeverVFXManager : MonoBehaviour
{
    public static FeverVFXManager Instance;

    [Header("파티클 시스템")]
    public ParticleSystem feverParticles;

    [Header("Fade 애니메이션 설정")]
    [Range(0.1f, 2f)]
    public float fadeInDuration = 0.5f;

    [Range(0.1f, 2f)]
    public float fadeOutDuration = 0.3f;

    [Header("파티클 강도 설정")]
    [Range(0f, 1000f)]
    public float maxEmissionRate = 100f;

    [Range(0f, 10f)]
    public float maxStartSize = 1f;

    private bool isActive = false;
    private Coroutine currentFade;
    private ParticleSystemRenderer particleRenderer;
    private Canvas parentCanvas;
    private Camera mainCamera;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        mainCamera = Camera.main;

        parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null)
        {
            parentCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            parentCanvas.worldCamera = mainCamera;
            parentCanvas.planeDistance = 0.1f;
            parentCanvas.sortingOrder = 9999;
        }

        if (feverParticles != null)
        {
            particleRenderer = feverParticles.GetComponent<ParticleSystemRenderer>();
            if (particleRenderer != null)
            {
                particleRenderer.sortingLayerName = "UI";
                particleRenderer.sortingOrder = 10000;

                var main = feverParticles.main;
                main.simulationSpace = ParticleSystemSimulationSpace.World;
            }
        }
    }

    void Start()
    {
        if (feverParticles != null)
            feverParticles.gameObject.SetActive(false);
    }

    public void StartFeverVFX()
    {
        if (feverParticles == null) return;
        if (isActive) return;

        isActive = true;

        if (currentFade != null)
            StopCoroutine(currentFade);

        currentFade = StartCoroutine(FadeInParticles());
    }

    public void StopFeverVFX()
    {
        if (feverParticles == null) return;
        if (!isActive) return;

        isActive = false;

        if (currentFade != null)
            StopCoroutine(currentFade);

        currentFade = StartCoroutine(FadeOutParticles());
    }

    IEnumerator FadeInParticles()
    {
        feverParticles.gameObject.SetActive(true);

        if (mainCamera != null)
        {
            Vector3 screenCenter = new Vector3(Screen.width / 2f, Screen.height / 2f, parentCanvas.planeDistance);
            Vector3 worldPos = mainCamera.ScreenToWorldPoint(screenCenter);
            feverParticles.transform.position = worldPos;
        }

        feverParticles.Clear();
        feverParticles.Play();

        SetParticleIntensity(0f);

        float elapsed = 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeInDuration;
            float intensity = 1f - (1f - t) * (1f - t);
            SetParticleIntensity(intensity);
            yield return null;
        }

        SetParticleIntensity(1f);
        currentFade = null;
    }

    IEnumerator FadeOutParticles()
    {
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeOutDuration;
            float intensity = Mathf.Lerp(1f, 0f, t * t);
            SetParticleIntensity(intensity);
            yield return null;
        }

        SetParticleIntensity(0f);
        feverParticles.Stop();
        feverParticles.Clear();
        feverParticles.gameObject.SetActive(false);
        currentFade = null;
    }

    void SetParticleIntensity(float intensity)
    {
        if (feverParticles == null) return;

        var emission = feverParticles.emission;
        emission.rateOverTime = intensity * maxEmissionRate;

        var main = feverParticles.main;
        main.startSize = intensity * maxStartSize;

        var mainColor = main.startColor;
        Color color = mainColor.color;
        color.a = intensity;
        main.startColor = color;
    }

    public void ForceReset()
    {
        if (currentFade != null)
            StopCoroutine(currentFade);

        isActive = false;

        if (feverParticles != null)
        {
            feverParticles.Stop();
            feverParticles.Clear();
            feverParticles.gameObject.SetActive(false);
        }
    }
}