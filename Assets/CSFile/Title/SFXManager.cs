using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("볼륨 설정")]
    [Range(0f, 1f)]
    public float masterVolume = 1f;

    private AudioSource audioSource;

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
            return;
        }

        masterVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = masterVolume;
    }

    public void PlayOneShot(AudioClip clip)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip, masterVolume);
    }

    public void PlayOneShot(AudioClip clip, float volumeScale)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip, masterVolume * volumeScale);
    }

    public void PlayAtPosition(AudioClip clip, Vector3 position, float volumeScale = 1f)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position, masterVolume * volumeScale);
    }

    public void Stop()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        audioSource.volume = masterVolume;
    }

    public float GetMasterVolume()
    {
        return masterVolume;
    }
}