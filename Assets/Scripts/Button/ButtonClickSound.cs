using UnityEngine;
using UnityEngine.UI;

// Put this on a Button (or on your Button PREFAB) and assign a click sound.
// Works together with NavigationButton or normal OnClick - no OnClick setup needed.
[RequireComponent(typeof(Button))]
public class ButtonClickSound : MonoBehaviour
{
    [SerializeField] private AudioClip _clickSound;

    // ONE AudioSource shared by all buttons (static), kept alive between scenes.
    // Otherwise a button that loads a new scene would cut its own sound off.
    private static AudioSource _sharedSource;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(PlayClick);
    }

    private void PlayClick()
    {
        if (_clickSound == null) return;

        // Created the first time any button is clicked
        if (_sharedSource == null)
        {
            GameObject soundObject = new GameObject("UIClickSound");
            DontDestroyOnLoad(soundObject);                  // survives scene changes
            _sharedSource = soundObject.AddComponent<AudioSource>();
            _sharedSource.playOnAwake = false;
        }

        _sharedSource.PlayOneShot(_clickSound, VolumeSettings.SfxVolume);   // follows the Settings volume
    }
}
