using System.Collections;
using UnityEngine;

public class DiveComputer : Singleton<DiveComputer>
{
    public bool IsLookingAtComputer { get; private set; }
    [SerializeField] private float slowdownDuration = 1.0f;

    private Coroutine changeSpeedCoroutine;

    public void OnPointerEnter()
    {
        IsLookingAtComputer = true;
        if (changeSpeedCoroutine != null)
            StopCoroutine(changeSpeedCoroutine);
        changeSpeedCoroutine = StartCoroutine(nameof(Slowdown), slowdownDuration);
    }

    public void OnPointerExit()
    {
        IsLookingAtComputer = false;
        if (changeSpeedCoroutine != null)
            StopCoroutine(changeSpeedCoroutine);
        changeSpeedCoroutine = StartCoroutine(nameof(SpeedUp), slowdownDuration);
    }

    private IEnumerator Slowdown(float duration)
    {
        float startProgress = Mathf.Pow(1f - Time.timeScale, 2f);
        float elapsed = 0f;
        float remainingDuration = duration * (1f - startProgress);

        while (elapsed < remainingDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Lerp(startProgress, 1f, elapsed / remainingDuration);
            Time.timeScale = 1f - Mathf.Sqrt(t);

            yield return null;
        }

        Time.timeScale = 0f;
    }

    private IEnumerator SpeedUp(float duration)
    {
        float startProgress = Mathf.Pow(Time.timeScale, 0.5f);
        float elapsed = 0f;
        float remainingDuration = duration * (1f - startProgress);

        while (elapsed < remainingDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Lerp(startProgress, 1f, elapsed / remainingDuration);
            Time.timeScale = Mathf.Pow(t, 2f);

            yield return null;
        }

        Time.timeScale = 1f;
    }
}
