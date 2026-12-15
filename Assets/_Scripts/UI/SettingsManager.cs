using System.Collections.Generic;
using UnityEngine;

public class SettingsManager : Singleton<SettingsManager>
{
    [Header("Comfort")]
    [SerializeField] private GazeNumberField turningStep;
    [SerializeField] private GazeNumberField turningSpeed;
    [SerializeField] private GazeNumberField gazeHoldTime;
    [SerializeField] private GazeButton snapTurning;
    [SerializeField] private GazeButton maskOverlay;

    [Header("Audio")]
    [SerializeField] private GazeNumberField masterVolume;
    [SerializeField] private GazeNumberField musicVolume;
    [SerializeField] private GazeNumberField effectsVolume;
    [SerializeField] private GazeButton musicMuted;
    [SerializeField] private GazeButton effectsMuted;

    Dictionary<string, GazeNumberField> numberFields;
    Dictionary<string, GazeButton> buttons;

    private const string TurningStepKey = "turningStep";
    private const string TurningSpeedKey = "turningSpeed";
    private const string GazeHoldTimeKey = "gazeHoldTime";
    private const string SnapTurningKey = "snapTurning";
    private const string MaskOverlayKey = "maskOverlay";

    private const string MasterVolumeKey = "masterVolume";
    private const string MusicVolumeKey = "musicVolume";
    private const string EffectsVolumeKey = "effectsVolume";
    private const string MusicMutedKey = "musicMuted";
    private const string EffectsMutedKey = "effectsMuted";

    private void Start()
    {
        numberFields = new()
        {
            [TurningStepKey] = turningStep,
            [TurningSpeedKey] = turningSpeed,
            [GazeHoldTimeKey] = gazeHoldTime,
            [MasterVolumeKey] = masterVolume,
            [MusicVolumeKey] = musicVolume,
            [EffectsVolumeKey] = effectsVolume,
        };
        buttons = new()
        {
            [SnapTurningKey] = snapTurning,
            [MaskOverlayKey] = maskOverlay,
            [MusicMutedKey] = musicMuted,
            [EffectsMutedKey] = effectsMuted,
        };

        foreach (var pair in numberFields)
            ApplyFromPrefs(pair.Key, pair.Value);
        foreach (var pair in buttons)
            ApplyFromPrefs(pair.Key, pair.Value);
    }

    public void TurningStep(float value) => SetValue(TurningStepKey, value);
    public void TurningSpeed(float value) => SetValue(TurningSpeedKey, value);
    public void GazeHoldTime(float value) => SetValue(GazeHoldTimeKey, value);
    public void SnapTurning(bool value) => SetValue(SnapTurningKey, value);
    public void MaskOverlay(bool value) => SetValue(MaskOverlayKey, value);

    public void MasterVolume(float value) => SetValue(MasterVolumeKey, value);
    public void MusicVolume(float value) => SetValue(MusicVolumeKey, value);
    public void EffectsVolume(float value) => SetValue(EffectsVolumeKey, value);
    public void MusicMuted(bool value) => SetValue(MusicMutedKey, value);
    public void EffectsMuted(bool value) => SetValue(EffectsMutedKey, value);


    private void SetValue(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    private void SetValue(string key, bool value)
    {
        PlayerPrefs.SetFloat(key, value ? 1f : 0f);
        PlayerPrefs.Save();
    }

    private void ApplyFromPrefs(string key, GazeNumberField numberField)
        => numberField.SetValue(PlayerPrefs.GetFloat(key, numberField.GetValue()));
    
    private void ApplyFromPrefs(string key, GazeButton button)
        => button.SetState(PlayerPrefs.GetFloat(key, button.GetState() ? 1f : 0f) > 0.5f);


}
