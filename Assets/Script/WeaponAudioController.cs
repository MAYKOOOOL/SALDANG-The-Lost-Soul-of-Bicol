using UnityEngine;

public class WeaponAudioController : MonoBehaviour
{
    [Tooltip("The unique sound clip for this weapon's attack.")]
    [SerializeField] private AudioClip attackClip;

    public void PlayAttackSFX()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(attackClip);
        }
        else
        {
            Debug.LogWarning($"AudioManager not found! Cannot play SFX for {gameObject.name}.");
        }
    }
}