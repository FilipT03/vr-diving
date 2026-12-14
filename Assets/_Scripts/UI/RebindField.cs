using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class RebindField : MonoBehaviour
{
    [SerializeField] private string actionKey;
    [SerializeField] private TextMeshProUGUI fieldText;

    private InputAction action;
    bool ignoredFirstEnable = false;

    private void Start()
    {
        action = InputSystem.actions.FindAction(actionKey);
        if (action == null)
        {
            Debug.LogWarning("Action not found for key: " + actionKey);
            return;
        }
        fieldText.text = BindingManager.Instance.GetBindingName(action);
        BindingManager.Instance.keySwapped += UpdateText;
    }

    private void OnEnable()
    {
        // Ignore first OnEnable so the callback is set in Start, when BindingManager is definitely initialized.
        if (!ignoredFirstEnable)
        {
            ignoredFirstEnable = true;
            return;
        }
        if (BindingManager.Instance != null)
            BindingManager.Instance.keySwapped += UpdateText;
    }

    private void OnDisable()
    {
        if (BindingManager.Instance != null)
            BindingManager.Instance.keySwapped -= UpdateText;
    }

    public void StartRebind()
    {
        if (action == null)
            return;
        if (BindingManager.Instance.IsListening)
            return;
        Action<bool> onFinished = (success) =>
        {
            UpdateText();
        };
        BindingManager.Instance.StartRebind(action, onFinished);
        fieldText.text = "...";
    }

    private void UpdateText()
    {
        fieldText.text = BindingManager.Instance.GetBindingName(action);
    }

    public void ResetBinding()
    {
        if (action != null)
            BindingManager.Instance.ResetBinding(action);
        UpdateText();
    }
}
