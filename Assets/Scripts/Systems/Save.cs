using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[DefaultExecutionOrder(-100)]
public sealed class Save : MonoBehaviour
{
    private const string Prefix = "Exhibit.Settings.";

    [Header("Narration")]
    [SerializeField] private TTS tts;
    [SerializeField] private UnityEngine.UI.Toggle voiceOver;
    [SerializeField] private UnityEngine.UI.Slider ttsVolume;
    [Header("Exhibit Preferences")]
    [SerializeField] private UnityEngine.UI.Toggle colorblindness;
    [SerializeField] private UnityEngine.UI.Slider musicVolume;
    [SerializeField] private UnityEngine.UI.Slider brightness;
    [SerializeField] private UnityEngine.UI.Slider mouseSensitivity;

    public float MusicLevel => musicVolume.normalizedValue;
    public event Action<float> MusicLevelChanged;
    private readonly List<Action> unbind = new List<Action>();
    private float flushAt;
    private bool dirty;

    private void Awake()
    {
        BindToggle("VoiceOver", voiceOver);
        BindToggle("Colorblindness", colorblindness);
        BindSlider("TTSVolume", ttsVolume);
        BindSlider("MusicVolume", musicVolume);
        musicVolume.onValueChanged.AddListener(NotifyMusicLevel);
        BindSlider("Brightness", brightness);
        BindSlider("MouseSensitivity", mouseSensitivity);
        tts.SetSpeed(PlayerPrefs.GetFloat(Prefix + "TTSSpeed", tts.Speed));
        tts.SpeedChanged += SaveSpeed;
    }

    private void OnDestroy()
    {
        if (tts != null) tts.SpeedChanged -= SaveSpeed;
        if (musicVolume != null) musicVolume.onValueChanged.RemoveListener(NotifyMusicLevel);
        foreach (var remove in unbind) remove();
        Flush();
    }

    private void NotifyMusicLevel(float value) => MusicLevelChanged?.Invoke(MusicLevel);

    private void BindToggle(string name, UnityEngine.UI.Toggle control)
    {
        string key = Prefix + name;
        control.SetIsOnWithoutNotify(PlayerPrefs.GetInt(key, control.isOn ? 1 : 0) != 0);
        UnityAction<bool> changed = value =>
        {
            PlayerPrefs.SetInt(key, value ? 1 : 0);
            ScheduleFlush();
        };
        control.onValueChanged.AddListener(changed);
        unbind.Add(() => { if (control != null) control.onValueChanged.RemoveListener(changed); });
    }

    private void BindSlider(string name, UnityEngine.UI.Slider control)
    {
        string key = Prefix + name;
        control.SetValueWithoutNotify(PlayerPrefs.GetFloat(key, control.value));
        UnityAction<float> changed = value => SaveFloat(key, value);
        control.onValueChanged.AddListener(changed);
        unbind.Add(() => { if (control != null) control.onValueChanged.RemoveListener(changed); });
    }

    private void SaveSpeed(float value) => SaveFloat(Prefix + "TTSSpeed", value);

    private void SaveFloat(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        ScheduleFlush();
    }

    private void ScheduleFlush()
    {
        dirty = true;
        flushAt = Time.unscaledTime + 0.3f;
    }

    private void Update()
    {
        if (dirty && Time.unscaledTime >= flushAt) Flush();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) Flush();
    }

    private void OnApplicationQuit() => Flush();

    private void Flush()
    {
        if (!dirty) return;
        PlayerPrefs.Save();
        dirty = false;
    }
}
