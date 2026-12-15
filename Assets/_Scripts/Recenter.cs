using Google.XR.Cardboard;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Recenter : Singleton<Recenter>
{
    [SerializeField] private GameObject timerHolder;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private int recenterTime = 5;

    private float timer;
    private InputAction recenterAction;

    private void Awake()
    {
        recenterAction = InputSystem.actions.FindAction("Select");
    }

    private void OnEnable() => recenterAction.performed += RecenterInput;
    private void OnDisable() => recenterAction.performed -= RecenterInput;

    private void RecenterInput(InputAction.CallbackContext context)
    {
#if !UNITY_EDITOR
        Api.Recenter();
#else
        print("Recentered");
#endif
    }

    public void StartRecenterTimer()
    {
        StopAllCoroutines();
        StartCoroutine(nameof(TimerCoroutine));
    }

    private IEnumerator TimerCoroutine()
    {
        timerHolder.SetActive(true);
        timer = recenterTime;
        while (timer > 0)
        {
            yield return new WaitForSecondsRealtime(1.0f);
            timer--;
            timerText.text = timer.ToString("0");
        }
#if !UNITY_EDITOR
        Api.Recenter();
#else
        print("Recentered");
#endif
        timerHolder.SetActive(false);
    }
}
