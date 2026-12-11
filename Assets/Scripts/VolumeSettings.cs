using UnityEngine;

// Static helper, NOT attached to any GameObject.
// Saves Music and Sound (SFX) volume in PlayerPrefs, as numbers from 0 to 1.
// These are device settings, so they are the same for every profile.
// (Not called "AudioSettings" because Unity already has a class with that name.)
public static class VolumeSettings
{
    private const string MusicKey = "MusicVolume";
    private const string SfxKey = "SfxVolume";
    private const float DefaultVolume = 0.7f;

    // Scripts can subscribe to this to react when a volume changes (e.g. MusicPlayer)
    public static event System.Action OnVolumeChanged;

    public static float MusicVolume
    {
        get { return PlayerPrefs.GetFloat(MusicKey, DefaultVolume); }
        set
        {
            PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value));   // Clamp01 keeps it between 0 and 1
            OnVolumeChanged?.Invoke();                              // ?. = only if someone is listening
        }
    }

    public static float SfxVolume
    {
        get { return PlayerPrefs.GetFloat(SfxKey, DefaultVolume); }
        set
        {
            PlayerPrefs.SetFloat(SfxKey, Mathf.Clamp01(value));
            OnVolumeChanged?.Invoke();
        }
    }
}
