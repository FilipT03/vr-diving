using UnityEngine;

public class Tutorial : MonoBehaviour
{
    private void Start()
    {
        WorldMenu.Instance.enabled = false;
        WorldMenu.Instance.InMenu = true;
        Time.timeScale = 0;
    }

    public void CloseTutorial()
    {
        WorldMenu.Instance.enabled = true;
        WorldMenu.Instance.InMenu = false;
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }
}
