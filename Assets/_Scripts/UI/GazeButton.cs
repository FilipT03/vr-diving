using TemplateScripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider))]
public class GazeButton : MonoBehaviour
{
    public enum HighlightMode
    {
        Multiply,
        Add,
        Asign
    }

    [Header("Highlight")]
    [SerializeField] private bool highlight;
    [SerializeField] private bool holdClickColor;
    [SerializeField] private HighlightMode highlightMode = HighlightMode.Multiply;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color hoverColor = new Color(0.9f, 0.9f, 0.9f);
    [SerializeField] private Color clickColor = new Color(0.8f, 0.8f, 0.8f);
    private Image image;
    private Color startColor;
    private bool holdingColor;

    [Header("Events")]
    [SerializeField] private UnityEvent OnPointerEnterEvent;
    [SerializeField] private UnityEvent OnPointerExitEvent;
    [SerializeField] private UnityEvent OnPointerClickEvent;
    [SerializeField] private UnityEvent<bool> OnToggle;

    [Header("Toggle")]
    [SerializeField] private bool isToggle;
    [SerializeField] private Sprite spriteOn, spriteOff;
    [SerializeField] private bool isOn;

    
    [Header("Sound")]
    [SerializeField] private bool playSound = true;
    [SerializeField] private AudioClip hoverClip, selectClip;
    [SerializeField] private float volume = 1;
    
    public void OnPointerEnter()
    {
        OnPointerEnterEvent?.Invoke();
        if (highlight && !holdingColor)
            if (image != null)
                image.color = ApplyColor(startColor, hoverColor);
        if (playSound)
            AudioManager.Instance.PlaySound(hoverClip, volume);
    }

    public void OnPointerExit()
    {
        OnPointerExitEvent?.Invoke();
        if (highlight && !holdingColor)
            if (image != null)
                image.color = ApplyColor(startColor, normalColor);
    }

    public void OnPointerClick()
    {
        OnPointerClickEvent?.Invoke();
        if (highlight)
        {
            if (image != null)
                image.color = ApplyColor(startColor, clickColor);
            if (holdClickColor)
                holdingColor = true;
        }
        if (isToggle)
            SetState(!isOn);
        if (playSound)
            AudioManager.Instance.PlaySound(selectClip, volume);
    }

    private void Awake()
    {
        if (transform is RectTransform rectTransform)
        {
            Canvas.ForceUpdateCanvases();
            var rect = ((RectTransform)transform).rect;
            var box = GetComponent<BoxCollider>();
            box.center = rect.center;
            box.size = new Vector3(rect.width, rect.height, 10f);
            box.isTrigger = true;
        }

        if (!TryGetComponent<Image>(out image))
            highlight = false;
        else
            startColor = image.color;

        if (isToggle && image != null)
        {
            if (isOn)
                image.sprite = spriteOn;
            else
                image.sprite = spriteOff;
        }
    }

    private Color ApplyColor(Color baseColor, Color value)
    {
        if (highlightMode == HighlightMode.Multiply)
            return baseColor * value;
        else if (highlightMode == HighlightMode.Add)
            return baseColor + value;
        else if (highlightMode == HighlightMode.Asign)
            return value;
        return baseColor;
    }

    public void SetColor(Color color)
    {
        if (image != null)
        {
            image.color = color;
            startColor = color;
        }
    }

    public void ResetHold()
    {
        holdingColor = false;
        image.color = ApplyColor(startColor, normalColor);
    }

    public void ApplyHold()
    {
        holdingColor = true;
        image.color = ApplyColor(startColor, clickColor);
    }

    public void SetState(bool state)
    {
        isOn = state;
        if (image != null)
        {
            if (isOn)
                image.sprite = spriteOn;
            else
                image.sprite = spriteOff;
        }
        OnToggle.Invoke(isOn);
    }

    public bool GetState() => isOn;
}
