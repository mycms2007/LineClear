
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class BlinkingImage : MonoBehaviour
{
    public Image image;
    public float blinkSpeed = 0.8f;

    void Start()
    {
        if (image == null)
        {
            image = GetComponent<Image>();
        }

        StartCoroutine(Blink());
    }

    IEnumerator Blink()
    {
        while (true)
        {
            // 투명하게
            Color color = image.color;
            color.a = 0f;
            image.color = color;

            yield return new WaitForSeconds(blinkSpeed);

            // 불투명하게
            color.a = 1f;
            image.color = color;

            yield return new WaitForSeconds(blinkSpeed);
        }
    }
}