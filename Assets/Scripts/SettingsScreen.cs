using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Put this on any GameObject in the Settings scene.
// UI: two Sliders (Min 0, Max 1) and two texts that show the percentage.
public class SettingsScreen : MonoBehaviour
{
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;
    [SerializeField] private TMP_Text _musicValueText;   // shows "70%"
    [SerializeField] private TMP_Text _sfxValueText;

    [Header("Optional: plays when the SFX slider is released, to test the volume")]
    [SerializeField] private AudioSource _previewSource;
    [SerializeField] private AudioClip _previewClip;

    private void Start()
    {
        // 1) Show the saved values FIRST...
        _musicSlider.value = VolumeSettings.MusicVolume;
        _sfxSlider.value = VolumeSettings.SfxVolume;
        UpdateTexts();

        // 2) ...THEN listen for changes (so setting the start values doesn't trigger saving)
        _musicSlider.onValueChanged.AddListener(OnMusicChanged);
        _sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    private void OnMusicChanged(float value)
    {
        VolumeSettings.MusicVolume = value;   // music volume changes live while dragging
        UpdateTexts();
    }

    private void OnSfxChanged(float value)
    {
        VolumeSettings.SfxVolume = value;
        UpdateTexts();
    }

    // PUBLIC: optional. Add an Event Trigger (PointerUp) on the SFX slider and call this,
    // or make a "Test sound" button for it.
    public void PlayPreview()
    {
        if (_previewSource != null && _previewClip != null)
            _previewSource.PlayOneShot(_previewClip, VolumeSettings.SfxVolume);
    }

    private void UpdateTexts()
    {
        _musicValueText.text = Mathf.RoundToInt(_musicSlider.value * 100) + "%";
        _sfxValueText.text = Mathf.RoundToInt(_sfxSlider.value * 100) + "%";
    }

    // Write to disk when leaving the screen
    private void OnDisable()
    {
        PlayerPrefs.Save();
    }
}
