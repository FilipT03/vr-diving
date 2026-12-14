using Google.XR.Cardboard;
using System.Collections;
using TMPro;
using UnityEngine;

public class Recenter : Singleton<Recenter>
{
    [SerializeField] private GameObject timerHolder;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private int recenterTime = 5;

    private float timer;

    public void StartRecenterTimer()
    {
        StopAllCoroutines();
        StartCoroutine(nameof(TimerCoroutine));
    }

    private IEnumerator TimerCoroutine()
    {
        timerHolder.SetActive(true);
        print("a");
        timer = recenterTime;
        print("b");
        while (timer > 0)
        {
        print("c");
            yield return new WaitForSecondsRealtime(1.0f);
            timer--;
            timerText.text = timer.ToString("0");
        }
        print("d");
#if !UNITY_EDITOR
        Api.Recenter();
#else
        print("Recentered");
#endif
        timerHolder.SetActive(false);
    }
}
