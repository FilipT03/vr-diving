using UnityEngine;
using UnityEngine.UI;

public class ComputerMenuButton : MonoBehaviour
{
    [SerializeField] private Image menuIcon;
    [SerializeField] private Sprite pauseSprite, resumeSprite;

    // Forward pointer calls to slowdown as menu button is part of the dive computer
    public void OnPointerEnter() => GazeSlowdown.Instance.OnPointerEnter();
    public void OnPointerExit() => GazeSlowdown.Instance.OnPointerExit();
    public void OnPointerClick()
    {
        if (!WorldMenu.Instance.InMenu)
        {
            WorldMenu.Instance.OpenMenu();
            menuIcon.sprite = resumeSprite;
        }
        else
        {
            WorldMenu.Instance.CloseMenu();
            menuIcon.sprite = pauseSprite;
        }
    }
}
