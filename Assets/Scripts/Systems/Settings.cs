using UnityEngine;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;

    [Header("Sliders")]
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private Slider mouseSensitivitySlider;

    [Header("References")]
    [SerializeField] private Image brightnessOverlay;
    [SerializeField] private ViewerController viewerController;

    private void Start()
    {
        // The overlay must allow clicks through it.
        brightnessOverlay.raycastTarget = false;

        brightnessSlider.onValueChanged.AddListener(SetBrightness);
        mouseSensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);

        SetBrightness(brightnessSlider.value);
        if (!TryGetComponent<Save>(out _))
            mouseSensitivitySlider.SetValueWithoutNotify(20f);
        SetMouseSensitivity(mouseSensitivitySlider.value);
    }

    private bool? wasSettingsOpen;

    private void Update()
    {
        bool settingsOpen = settingsPanel.activeInHierarchy;

        if (wasSettingsOpen == settingsOpen) return;
        wasSettingsOpen = settingsOpen;
        viewerController.SetSettingsOpen(settingsOpen);
    }

    public void SetBrightness(float value)
    {
        // 100 = normal brightness; 1 = darkest.
        float brightness = Mathf.Clamp(value, 1f, 100f) / 100f;
        float darkness = (1f - brightness) * 0.8f;

        brightnessOverlay.color = new Color(0f, 0f, 0f, darkness);
    }

    public void SetMouseSensitivity(float value)
    {

        if (viewerController != null)
        {
            viewerController.SetMouseSensitivity(Mathf.Clamp(value, 1f, 100f));
        }
    }

    private void OnDestroy()
    {
        if (brightnessSlider != null)
            brightnessSlider.onValueChanged.RemoveListener(SetBrightness);

        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.onValueChanged.RemoveListener(SetMouseSensitivity);
    }
}
