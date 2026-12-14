using UnityEngine;
using UnityEngine.Events;

public class ToggleSplitCases : MonoBehaviour
{
    [SerializeField] private UnityEvent onTurnOn, onTurnOff;

    public void OnToggle(bool value)
    {
        if (value)
            onTurnOn.Invoke();
        else
            onTurnOff.Invoke();
    }
}
