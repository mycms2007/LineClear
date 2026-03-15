using UnityEngine;
using UnityEngine.UI;

public class ExpBarSmoother : MonoBehaviour
{
    private Slider slider;
    private float targetValue;
    private float currentVelocity;

    [Header("부드러움 설정")]
    public float smoothTime = 0.1f; // 값이 작을수록 더 부드러움

    void Awake()
    {
        slider = GetComponent<Slider>();
        if (slider != null)
        {
            targetValue = slider.value;
        }
    }

    void Update()
    {
        if (slider != null && Mathf.Abs(slider.value - targetValue) > 0.01f)
        {
            slider.value = Mathf.SmoothDamp(slider.value, targetValue, ref currentVelocity, smoothTime);
        }
    }

    public void SetTargetValue(float target)
    {
        targetValue = target;
    }
}