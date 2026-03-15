using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 버튼에 붙여서 클릭 사운드를 자동으로 재생하는 컴포넌트
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonSoundEffect : MonoBehaviour
{
    [Header("버튼 클릭 사운드")]
    [Tooltip("이 버튼을 눌렀을 때 재생할 사운드")]
    public AudioClip clickSound;

    [Header("볼륨 설정")]
    [Tooltip("이 버튼만의 볼륨 조절 (0~1, SFXManager 볼륨에 곱해짐)")]
    [Range(0f, 1f)]
    public float volumeScale = 1f;

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
    }

    void OnEnable()
    {
        if (button != null)
        {
            button.onClick.AddListener(PlayClickSound);
        }
    }

    void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(PlayClickSound);
        }
    }

    void PlayClickSound()
    {
        if (clickSound != null && SFXManager.Instance != null)
        {
            SFXManager.Instance.PlayOneShot(clickSound, volumeScale);
        }
    }
}