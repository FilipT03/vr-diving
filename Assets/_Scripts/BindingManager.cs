using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class BindingManager : Singleton<BindingManager>
{
    const string SaveKey = "BindingOverrides";
    const string GamepadGroup = "Gamepad";

    [SerializeField] private InputActionAsset actions;
    [SerializeField] private float listenTimeout = 5f;

    InputActionRebindingExtensions.RebindingOperation activeRebind;

    public bool IsListening => activeRebind != null;
    public Action keySwapped;

    protected override void Awake()
    {
        base.Awake();

        string savedOverrides = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (!string.IsNullOrEmpty(savedOverrides))
            actions.LoadBindingOverridesFromJson(savedOverrides);
    }

    void OnDestroy()
    {
        activeRebind?.Dispose();
    }

    public void StartRebind(InputAction action, Action<bool> onFinished)
    {
        int bindingIndex = action.GetBindingIndex(group: GamepadGroup);
        if (bindingIndex < 0 || IsListening)
        {
            onFinished?.Invoke(false);
            return;
        }

        string previousPath = action.bindings[bindingIndex].effectivePath;
        bool wasEnabled = action.enabled;

        // The Input System only allows rebinding an action while it is disabled.
        action.Disable();

        var rebind = action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsHavingToMatchPath("<Gamepad>")   // ignore touch, keyboard and phone sensors
            .WithTimeout(listenTimeout)                    // no cancel button needed: any button could be the answer
            .WithMatchingEventsBeingSuppressed()           // the chosen press does not also trigger gameplay
            .OnMatchWaitForAnother(0.1f)                   // brief wait so a clean press wins over noise
            .OnComplete(_ => Finish(assigned: true))
            .OnCancel(_ => Finish(assigned: false));

        // Button actions must not land on a stick direction, so the sticks stay free for turning.
        if (action.type == InputActionType.Button)
        {
            rebind.WithControlsExcluding("<Gamepad>/leftStick")
                  .WithControlsExcluding("<Gamepad>/rightStick");
        }

        activeRebind = rebind.Start();

        void Finish(bool assigned)
        {
            activeRebind.Dispose();
            activeRebind = null;

            if (assigned)
            {
                SwapWithConflictingBinding(action, bindingIndex, previousPath);
                SaveOverrides();
                keySwapped.Invoke();
            }

            if (wasEnabled)
                action.Enable();

            onFinished?.Invoke(assigned);
        }
    }

    /// <summary>Text for the settings menu, using PlayStation button names where they exist.</summary>
    public string GetBindingName(InputAction action)
    {
        int bindingIndex = action.GetBindingIndex(group: GamepadGroup);
        if (bindingIndex < 0)
            return "Not set";

        string genericName = action.GetBindingDisplayString(bindingIndex, out _, out string controlPath);
        return PlayStationName(controlPath) ?? genericName;
    }

    public void ResetBinding(InputAction action)
    {
        int bindingIndex = action.GetBindingIndex(group: GamepadGroup);
        if (bindingIndex < 0)
            return;
        action.RemoveBindingOverride(bindingIndex);
        SaveOverrides();
    }

    public void ResetAllBindings()
    {
        actions.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(SaveKey);
        keySwapped.Invoke();
    }

    /// <summary>
    /// If another action already used the newly chosen control, it gets this action's old control,
    /// so two actions never share one button.
    /// </summary>
    static void SwapWithConflictingBinding(InputAction action, int bindingIndex, string previousPath)
    {
        string newPath = action.bindings[bindingIndex].effectivePath;

        foreach (InputAction other in action.actionMap.actions)
        {
            if (other == action)
                continue;

            for (int i = 0; i < other.bindings.Count; i++)
            {
                if (other.bindings[i].effectivePath == newPath)
                    other.ApplyBindingOverride(i, previousPath);
            }
        }
    }

    void SaveOverrides()
    {
        PlayerPrefs.SetString(SaveKey, actions.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();
    }

    static string PlayStationName(string controlPath) => controlPath switch
    {
        "buttonSouth" => "Cross",
        "buttonEast" => "Circle",
        "buttonWest" => "Square",
        "buttonNorth" => "Triangle",
        "leftShoulder" => "Left Shoulder",
        "rightShoulder" => "Right Shoulder",
        "leftTrigger" => "Left Trigger",
        "rightTrigger" => "Right Trigger",
        "leftStickPress" => "L3",
        "rightStickPress" => "R3",
        "start" => "Options",
        "select" => "Create",
        "leftStick" => "Left Stick",
        "rightStick" => "Right Stick",
        "dpad" => "D-Pad",
        _ => null
    };
}