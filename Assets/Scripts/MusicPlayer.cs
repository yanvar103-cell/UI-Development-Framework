using UnityEngine;

// Put this on a GameObject "MusicPlayer" (at the ROOT of the Hierarchy) in the TitleScreen scene,
// together with an AudioSource that has your music clip.
// It survives scene changes, so the music keeps playing in every scene.
[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    private static MusicPlayer _instance;   // static = shared, only ONE music player can exist
    private AudioSource _audioSource;

    private void Awake()
    {
        // Coming back to TitleScreen creates a second MusicPlayer: destroy the extra one
        if (_instance != null)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);       // don't delete this object when a new scene loads

        _audioSource = GetComponent<AudioSource>();
        _audioSource.loop = true;
        ApplyVolume();
        _audioSource.Play();
    }

    private void OnEnable()
    {
        VolumeSettings.OnVolumeChanged += ApplyVolume;   // subscribe: call ApplyVolume on every change
    }

    private void OnDisable()
    {
        VolumeSettings.OnVolumeChanged -= ApplyVolume;   // always unsubscribe when gone
    }

    private void ApplyVolume()
    {
        if (_audioSource != null)
            _audioSource.volume = VolumeSettings.MusicVolume;
    }
}
