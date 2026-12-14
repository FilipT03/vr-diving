using UnityEngine;

public class TestGaze : MonoBehaviour
{
    public void OnPointerEnter()
    {
        print($"{name}: pointer enter");
    }

    public void OnPointerExit()
    {
        print($"{name}: pointer exit");
    }

    public void OnPointerClick()
    {
        print($"{name}: pointer click");
    }
}
