using UnityEngine;
using UnityEngine.UI;

public class AudioController : MonoBehaviour
{
    public void PlayButtonClickSFX()
    {

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
        else
        {
            Debug.LogWarning("AudioManager instance not found. Button Click SFX not played.");
        }
    }
    public void PlayWeaponSFX()
    {
        if (AudioManager.Instance != null)
        {
            Debug.LogWarning("PlayWeapon() needs to be implemented in AudioManager for this to work.");
        }
    }

    // --- Volume Control Accessors ---

    public void IncreaseBGM()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.IncreaseBGMVolume();
    }

    public void DecreaseBGM()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.DecreaseBGMVolume();
    }

    public void IncreaseSFX()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.IncreaseSFXVolume();
    }

    public void DecreaseSFX()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.DecreaseSFXVolume();
    }
}