using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.UI;

public class JudgementEffectManager : MonoBehaviour
{
    public static JudgementEffectManager Instance;

    [Header("판정 이펙트 UI")]
    public GameObject excellentEffect;
    public GameObject greatEffect;
    public GameObject goodEffect;

    [Header("보너스 패 이펙트 UI")]
    public GameObject deleteSomeEffect;
    public GameObject x2MultiplyEffect;
    public GameObject fever100Effect;
    public GameObject fever50Effect;
    public GameObject timeEffect;

    [Header("신바람 모드 이펙트 UI")]
    public GameObject feverModeStartEffect;

    [Header("애니메이션 설정")]
    [Tooltip("첫 번째 오버슛 크기")]
    public float firstOvershoot = 1.3f;

    [Tooltip("첫 번째 오버슛 시간")]
    public float firstOvershootTime = 0.1f;

    [Tooltip("두 번째 언더슛 크기")]
    public float secondUndershoot = 0.9f;

    [Tooltip("두 번째 언더슛 시간")]
    public float secondUndershootTime = 0.08f;

    [Tooltip("세 번째 오버슛 크기")]
    public float thirdOvershoot = 1.05f;

    [Tooltip("세 번째 오버슛 시간")]
    public float thirdOvershootTime = 0.06f;

    [Tooltip("최종 안착 크기")]
    public float finalScale = 1.0f;

    [Tooltip("안착 시간")]
    public float settleTime = 0.06f;

    [Tooltip("유지 시간")]
    public float holdDuration = 0.3f;

    [Tooltip("사라지는 시간")]
    public float fadeDuration = 0.1f;

    [Header("신바람 모드 타이포 체류시간")]
    [Tooltip("신바람 모드 타이포만 화면에 머무는 시간 (초)")]
    [Range(0.3f, 3f)]
    public float feverModeHoldDuration = 1.5f;

    [Header("사운드")]
    public AudioClip feverModeStartSound;

    [Header("파티클 이펙트")]
    public JudgementParticleEffect particleEffect;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (excellentEffect != null) excellentEffect.SetActive(false);
        if (greatEffect != null) greatEffect.SetActive(false);
        if (goodEffect != null) goodEffect.SetActive(false);
        if (deleteSomeEffect != null) deleteSomeEffect.SetActive(false);
        if (x2MultiplyEffect != null) x2MultiplyEffect.SetActive(false);
        if (fever100Effect != null) fever100Effect.SetActive(false);
        if (fever50Effect != null) fever50Effect.SetActive(false);
        if (timeEffect != null) timeEffect.SetActive(false);

        if (feverModeStartEffect != null) feverModeStartEffect.SetActive(false);
    }

    public void ShowExcellentEffect()
    {
        if (excellentEffect != null)
        {
            if (particleEffect != null)
            {
                particleEffect.PlayEffect(JudgementParticleEffect.JudgementType.Excellent);
            }

            StartCoroutine(PuyoPuyoEffect(excellentEffect, holdDuration));
        }
    }

    public void ShowGreatEffect()
    {
        if (greatEffect != null)
        {
            if (particleEffect != null)
            {
                particleEffect.PlayEffect(JudgementParticleEffect.JudgementType.Great);
            }

            StartCoroutine(PuyoPuyoEffect(greatEffect, holdDuration));
        }
    }

    public void ShowGoodEffect()
    {
        if (goodEffect != null)
        {
            if (particleEffect != null)
            {
                particleEffect.PlayEffect(JudgementParticleEffect.JudgementType.Good);
            }

            StartCoroutine(PuyoPuyoEffect(goodEffect, holdDuration));
        }
    }

    // ⭐⭐⭐ 신바람 모드 타이포 + SFX
    public void ShowFeverModeStartEffect()
    {
        // ⭐ 피버 모드 시작 SFX 재생!
        if (feverModeStartSound != null && SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayOneShot(feverModeStartSound);
        }

        if (feverModeStartEffect != null)
        {
            StartCoroutine(PuyoPuyoEffect(feverModeStartEffect, feverModeHoldDuration));
        }
    }

    public enum BonusType
    {
        DeleteSome,
        X2Multiply,
        Fever100,
        Fever50,
        Time
    }

    public void ShowBonusEffect(BonusType type)
    {
        GameObject effectToShow = null;

        switch (type)
        {
            case BonusType.DeleteSome:
                effectToShow = deleteSomeEffect;
                break;
            case BonusType.X2Multiply:
                effectToShow = x2MultiplyEffect;
                break;
            case BonusType.Fever100:
                effectToShow = fever100Effect;
                break;
            case BonusType.Fever50:
                effectToShow = fever50Effect;
                break;
            case BonusType.Time:
                effectToShow = timeEffect;
                break;
        }

        if (effectToShow != null)
        {
            StartCoroutine(PuyoPuyoEffect(effectToShow, holdDuration));
        }
    }

    IEnumerator PuyoPuyoEffect(GameObject effect, float customHoldDuration)
    {
        effect.SetActive(true);
        RectTransform rect = effect.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = effect.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = effect.AddComponent<CanvasGroup>();
        }

        canvasGroup.alpha = 1f;
        rect.localScale = Vector3.zero;

        // 1단계: 첫 번째 오버슛
        float elapsed = 0f;
        while (elapsed < firstOvershootTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / firstOvershootTime;
            float adjustedT = 1f - (1f - t) * (1f - t);
            float scale = Mathf.Lerp(0f, firstOvershoot, adjustedT);
            rect.localScale = Vector3.one * scale;
            yield return null;
        }

        // 2단계: 언더슛
        elapsed = 0f;
        while (elapsed < secondUndershootTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / secondUndershootTime;
            float scale = Mathf.Lerp(firstOvershoot, secondUndershoot, t);
            rect.localScale = Vector3.one * scale;
            yield return null;
        }

        // 3단계: 두 번째 오버슛
        elapsed = 0f;
        while (elapsed < thirdOvershootTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / thirdOvershootTime;
            float scale = Mathf.Lerp(secondUndershoot, thirdOvershoot, t);
            rect.localScale = Vector3.one * scale;
            yield return null;
        }

        // 4단계: 최종 안착
        elapsed = 0f;
        while (elapsed < settleTime)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / settleTime;
            float scale = Mathf.Lerp(thirdOvershoot, finalScale, t);
            rect.localScale = Vector3.one * scale;
            yield return null;
        }

        rect.localScale = Vector3.one * finalScale;

        // 5단계: 유지 (커스텀 시간 사용!)
        yield return new WaitForSeconds(customHoldDuration);

        // 6단계: 사라짐
        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            float scale = Mathf.Lerp(finalScale, 0f, t * t);
            rect.localScale = Vector3.one * scale;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            yield return null;
        }

        rect.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
        effect.SetActive(false);
    }

    [ContextMenu("테스트: Excellent")]
    void TestExcellent() { ShowExcellentEffect(); }

    [ContextMenu("테스트: Great")]
    void TestGreat() { ShowGreatEffect(); }

    [ContextMenu("테스트: Good")]
    void TestGood() { ShowGoodEffect(); }

    [ContextMenu("테스트: 신바람 모드 시작")]
    void TestFeverModeStart() { ShowFeverModeStartEffect(); }
}