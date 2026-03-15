using UnityEngine;
using TMPro;

public class BlinkingText : MonoBehaviour
{
    [Header("깜빡임 설정")]
    public float blinkSpeed = 0.5f;
    public bool fadeToZero = true;
    [Range(0f, 1f)]
    public float minAlpha = 0f;
    [Range(0f, 1f)]
    public float maxAlpha = 1f;

    [Header("자동 탐지")]
    public bool autoDetect = true;

    private TextMeshProUGUI textMeshPro;
    private float timer = 0f;
    private bool fadingOut = true;

    void Start()
    {
        if (autoDetect)
        {
            textMeshPro = GetComponent<TextMeshProUGUI>();
        }
    }

    void Update()
    {
        if (textMeshPro == null) return;

        timer += Time.unscaledDeltaTime;

        if (timer >= blinkSpeed)
        {
            timer = 0f;
            fadingOut = !fadingOut;
        }

        float alpha = fadingOut ? minAlpha : maxAlpha;
        Color color = textMeshPro.color;
        color.a = alpha;
        textMeshPro.color = color;
    }

    public void StartBlinking()
    {
        enabled = true;
        timer = 0f;
        fadingOut = true;
    }

    public void StopBlinking()
    {
        enabled = false;
        if (textMeshPro != null)
        {
            Color color = textMeshPro.color;
            color.a = maxAlpha;
            textMeshPro.color = color;
        }
    }

    public void SetBlinkSpeed(float speed)
    {
        blinkSpeed = speed;
    }
}