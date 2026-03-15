using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("UI 요소")]
    public GameObject dimBackground;
    public GameObject optionsUI;

    [Header("음악 버튼")]
    public Button musicOff;
    public Button musicMedium;
    public Button musicLoud;

    [Header("효과음 버튼")]
    public Button sfxOff;
    public Button sfxMedium;
    public Button sfxLoud;

    void Start()
    {
        musicOff.onClick.AddListener(() => SetMusicVolume(0f));
        musicMedium.onClick.AddListener(() => SetMusicVolume(0.5f));
        musicLoud.onClick.AddListener(() => SetMusicVolume(1f));

        sfxOff.onClick.AddListener(() => SetSFXVolume(0f));
        sfxMedium.onClick.AddListener(() => SetSFXVolume(0.5f));
        sfxLoud.onClick.AddListener(() => SetSFXVolume(1f));
    }

    void SetMusicVolume(float volume)
    {
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.SetBGMVolume(volume);
        }
        else
        {
            if (BGMManager.Instance != null)
                BGMManager.Instance.SetMasterVolume(volume);

            PlayerPrefs.SetFloat("BGMVolume", volume);
            PlayerPrefs.Save();
        }
    }

    void SetSFXVolume(float volume)
    {
        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.SetSFXVolume(volume);
        }
        else
        {
            if (SFXManager.Instance != null)
                SFXManager.Instance.SetMasterVolume(volume);

            PlayerPrefs.SetFloat("SFXVolume", volume);
            PlayerPrefs.Save();
        }
    }
}