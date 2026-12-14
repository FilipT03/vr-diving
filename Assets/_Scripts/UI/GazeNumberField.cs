using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class GazeNumberField : MonoBehaviour
{
    public enum Formatting
    {
        Whole,
        Decimal1,
        Decimal2,
    }

    [SerializeField] private float step;
    [SerializeField] private float value;
    [SerializeField] private float minValue = 0, maxValue = 1000;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Formatting formatting;
    [SerializeField] private UnityEvent<float> OnValueChanged;
    private string formattingString;

    private void Awake()
    {
        if (formatting == Formatting.Whole)
            formattingString = "0";
        else if (formatting == Formatting.Decimal1)
            formattingString = "F1";
        else if (formatting == Formatting.Decimal2)
            formattingString = "F2";
        UpdateText();
    }

    public void Increase() => SetValue(value + step);
    public void Decrease() => SetValue(value - step);

    private void UpdateText()
        => text.text = value.ToString(formattingString, CultureInfo.InvariantCulture);

    public void SetValue(float newValue)
    {
        newValue = Mathf.Round(newValue / step) * step;
        value = Mathf.Clamp(newValue, minValue, maxValue);
        OnValueChanged?.Invoke(value);
        UpdateText();
    }
    public float GetValue() => value;
}
