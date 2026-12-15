using UnityEngine;

public class GameCompleteMenu : MonoBehaviour
{
    private void OnEnable()
    {
        WorldMenu.Instance.enabled = false;
    }

    private void OnDisable()
    {
        WorldMenu.Instance.enabled = true;
    }

    public void CloseApplication() => Application.Quit();
}
