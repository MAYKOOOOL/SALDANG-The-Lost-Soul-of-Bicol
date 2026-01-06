// ButtonAnimationTrigger.cs

using UnityEngine;

public class ButtonAnimationTrigger : MonoBehaviour
{
    public Animator buttonsAnimator;

    private const string ANIM_TRIGGER_NAME = "StartGame";

    public void OnPlayButtonClicked()
    {
        if (buttonsAnimator != null)
        {
            buttonsAnimator.SetTrigger(ANIM_TRIGGER_NAME);
        }
        else
        {
            Debug.LogError("Buttons Animator is not assigned in the Inspector!");
        }
    }
}