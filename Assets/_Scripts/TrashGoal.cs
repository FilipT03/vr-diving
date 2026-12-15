using TemplateScripts;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using static Unity.VisualScripting.Member;

public class TrashGoal : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI counterText;
    [SerializeField] private AudioClip collectClip;
    [SerializeField] private AudioClip winClip;
    [SerializeField] private UnityEvent onCompleted;
    [SerializeField] private int normalLayer, glowLayer;

    private int total;
    private int collected;

    private void Start()
    {
        total = transform.childCount;
        UpdateText();
    }

    public void Collect(Transform item) => Collect(item.gameObject);
    public void Collect(GameObject item)
    {
        if (!item.activeSelf)
            return;

        item.SetActive(false);
        collected++;

        //AudioSource.PlayClipAtPoint(collectClip, item.transform.position);
        if (collected < total)
            AudioManager.Instance.PlaySound(collectClip, 0.9f, 1.1f);
        else
            AudioManager.Instance.PlaySound(winClip);

        UpdateText();

        if (collected == total)
            onCompleted.Invoke();
    }

    private void UpdateText() => counterText.text = $"Trash: {collected}/{total}";

    public void SetGlow(bool state)
    {
        Transform[] children = GetComponentsInChildren<Transform>();
        foreach (Transform child in children)
            child.gameObject.layer = state ? glowLayer : normalLayer;
    }
}