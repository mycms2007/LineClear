using UnityEngine;
using UnityEngine.UI;

public class CardBlink : MonoBehaviour
{
    public float blinkInterval = 0.5f;  // 깜빡이는 간격
    public float dimBrightness = 0.5f;  // 어두울 때 밝기 (0.5 = 절반)

    private Image image;
    private float timer = 0f;
    private bool isBright = true;
    private Color originalColor;

    void Start()
    {
        image = GetComponent<Image>();
        originalColor = image.color;  // 원본 색상 저장
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= blinkInterval)
        {
            timer = 0f;
            isBright = !isBright;

            if (isBright)
            {
                // 밝게 (원본 색상)
                image.color = originalColor;
            }
            else
            {
                // 어둡게 (색상에 dimBrightness 곱하기)
                image.color = originalColor * dimBrightness;
            }
        }
    }
}