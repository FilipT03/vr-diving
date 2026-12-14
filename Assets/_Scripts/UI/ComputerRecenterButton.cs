using UnityEngine;

public class ComputerRecenterButton : MonoBehaviour
{
    // Forward pointer calls to slowdown as recenter button is part of the dive computer
    public void OnPointerEnter() => GazeSlowdown.Instance.OnPointerEnter();
    public void OnPointerExit() => GazeSlowdown.Instance.OnPointerExit();
    public void OnPointerClick()
    {
        Recenter.Instance.StartRecenterTimer();
    }
}
