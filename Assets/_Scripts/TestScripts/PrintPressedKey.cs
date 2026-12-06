using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;

public class PrintPressedKey : MonoBehaviour
{
    private System.IDisposable eventListener;

    void OnEnable()
    {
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
        eventListener?.Dispose();
    }
}