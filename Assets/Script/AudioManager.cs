using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource footstepSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip footSteps;
    [SerializeField] private AudioClip weapon;

    [Header("Volume Control Settings")]
    [Tooltip("Number of volume steps, e.g., 5 for levels 0, 1, 2, 3, 4, 5.")]
    public int maxVolumeLevel = 5;

    // Private state variables
    private int _bgmLevel;
    private int _sfxLevel;

    // Constants for player preferences storage
    private const string BGM_VOL_KEY = "BGMVolumeLevel";
    private const string SFX_VOL_KEY = "SFXVolumeLevel";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 1. Load saved volume levels or set to max if none exist
            _bgmLevel = PlayerPrefs.GetInt(BGM_VOL_KEY, maxVolumeLevel);
            _sfxLevel = PlayerPrefs.GetInt(SFX_VOL_KEY, maxVolumeLevel);

        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        // 2. Apply the loaded levels to the sources
        ApplyBGMVolume(_bgmLevel);
        ApplySFXVolume(_sfxLevel);
        PlayBGM();
    }

    // --- Core Volume Application Methods ---

    private void ApplyBGMVolume(int level)
    {
        // Map the integer level (0 to maxVolumeLevel) to a float volume (0.0 to 1.0)
        float volume = (float)level / maxVolumeLevel;
        bgmSource.volume = volume;
    }

    private void ApplySFXVolume(int level)
    {
        // Map the integer level (0 to maxVolumeLevel) to a float volume (0.0 to 1.0)
        float volume = (float)level / maxVolumeLevel;
        sfxSource.volume = volume;
        if (footstepSource != null)
            footstepSource.volume = volume;
    }

    // --- Public Button Methods (Used by UI) ---

    public void IncreaseBGMVolume()
    {
        // Increase the level, but don't go past the max
        if (_bgmLevel < maxVolumeLevel)
        {
            _bgmLevel++;
            ApplyBGMVolume(_bgmLevel);
            PlayerPrefs.SetInt(BGM_VOL_KEY, _bgmLevel); // Save the new level
            PlayButtonClick(); // Optional: play sound on change
        }
    }

    public void DecreaseBGMVolume()
    {
        // Decrease the level, but don't go below 0
        if (_bgmLevel > 0)
        {
            _bgmLevel--;
            ApplyBGMVolume(_bgmLevel);
            PlayerPrefs.SetInt(BGM_VOL_KEY, _bgmLevel); // Save the new level
            PlayButtonClick();
        }
    }

    public void IncreaseSFXVolume()
    {
        if (_sfxLevel < maxVolumeLevel)
        {
            _sfxLevel++;
            ApplySFXVolume(_sfxLevel);
            PlayerPrefs.SetInt(SFX_VOL_KEY, _sfxLevel);
            PlayButtonClick();
        }
    }

    public void DecreaseSFXVolume()
    {
        if (_sfxLevel > 0)
        {
            _sfxLevel--;
            ApplySFXVolume(_sfxLevel);
            PlayerPrefs.SetInt(SFX_VOL_KEY, _sfxLevel);
            PlayButtonClick();
        }
    }

    public void PlayBGM()
    {
        if (bgmClip == null || bgmSource == null) return;

        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource.isPlaying)
            bgmSource.Stop();
    }

    public void PlayButtonClick()
    {
        if (buttonClickClip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(buttonClickClip, sfxSource.volume);
    }

    public void PlayWeapon()
    {
        if (weapon == null || sfxSource == null) return;
        sfxSource.PlayOneShot(weapon, sfxSource.volume);
    }

    public void PlayFootstep()
    {
        if (footSteps == null || footstepSource == null) return;
        footstepSource.PlayOneShot(footSteps, footstepSource.volume);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;
        sfxSource.PlayOneShot(clip, sfxSource.volume);
    }

    // ... (Other Play/Stop methods remain the same)
}