using UnityEngine;
using UnityEngine.UI;

public class ComputerGlowButton : MonoBehaviour
{
    [SerializeField] private Image glowIcon;
    [SerializeField] private Sprite glowSprite, noGlowSprite;
    [SerializeField] private TrashGoal trashGoal;
    private bool glowState = false;

    public void OnPointerEnter() => GazeSlowdown.Instance.OnPointerEnter();
    public void OnPointerExit() => GazeSlowdown.Instance.OnPointerExit();
    public void OnPointerClick()
    {
        glowState = !glowState;
        trashGoal.SetGlow(glowState);

        if (glowState)
            glowIcon.sprite = glowSprite;
        else
            glowIcon.sprite = noGlowSprite;
    }
}
