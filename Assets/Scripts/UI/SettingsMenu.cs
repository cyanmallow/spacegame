using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] UIDocument uiDocument;

    VisualElement overlay;
    Slider musicSlider, sfxSlider;
    Toggle fullscreenToggle;
    bool isOpen;

    void OnEnable()
    {
        var root = uiDocument.rootVisualElement;
        overlay = root.Q<VisualElement>("SettingsOverlay");
        musicSlider = root.Q<Slider>("MusicSlider");
        sfxSlider = root.Q<Slider>("SfxSlider");
        fullscreenToggle = root.Q<Toggle>("FullscreenToggle");

        root.Q<Button>("SettingsButton").clicked += () => SetOpen(true);
        root.Q<Button>("CloseButton").clicked += () => SetOpen(false);

        musicSlider.RegisterValueChangedCallback(e =>
        {
            MusicManager.Instance.SetMusicVolume(e.newValue);
            PlayerPrefs.SetFloat("musicVol", e.newValue);
        });
        sfxSlider.RegisterValueChangedCallback(e =>
        {
            MusicManager.Instance.SetSfxVolume(e.newValue);
            PlayerPrefs.SetFloat("sfxVol", e.newValue);
        });
        fullscreenToggle.RegisterValueChangedCallback(e =>
        {
            Screen.fullScreen = e.newValue;
            PlayerPrefs.SetInt("fullscreen", e.newValue ? 1 : 0);
        });

        overlay.style.display = DisplayStyle.None;
    }

    void Start()
    {
        // MusicManager may not exist yet in OnEnable, so sync here
        musicSlider.SetValueWithoutNotify(MusicManager.Instance.MusicVolume);
        sfxSlider.SetValueWithoutNotify(MusicManager.Instance.SfxVolume);

        bool fs = PlayerPrefs.GetInt("fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        fullscreenToggle.SetValueWithoutNotify(fs);
        Screen.fullScreen = fs;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetOpen(!isOpen);
    }

    void SetOpen(bool open)
    {
        isOpen = open;
        overlay.style.display = open ? DisplayStyle.Flex : DisplayStyle.None;
        Time.timeScale = open ? 0f : 1f;       // pause the day clock, customers, and timers
        if (!open) PlayerPrefs.Save();
    }
}