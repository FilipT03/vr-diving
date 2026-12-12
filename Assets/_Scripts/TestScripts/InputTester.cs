using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

public class InputTester : MonoBehaviour
{
    private System.IDisposable eventListener;

    private readonly bool doAnyInputLogging = false;

    void OnEnable()
    {
        if (doAnyInputLogging)
            eventListener = InputSystem.onAnyButtonPress.Call(control =>
            {
                Debug.Log(
                    $"Pressed: {control.displayName} " +
                    $"(Name: {control.name}, Path: {control.path}, " +
                    $"Device: {control.device.name})"
                );
            });
    }

    void OnDisable()
    {
        if (doAnyInputLogging)
            eventListener?.Dispose();
    }

}