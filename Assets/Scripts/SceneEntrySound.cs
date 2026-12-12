using System.Collections;
using UnityEngine;

// Plays a sound when the scene opens.
// Tip: put it on your SceneLoader object/prefab, which is already in every scene.
// Want a different sound in one scene? Just assign another clip on that scene's object.
[RequireComponent(typeof(AudioSource))]
public class SceneEntrySound : MonoBehaviour
{
    [SerializeField] private AudioClip _entrySound;
    [SerializeField] private float _delay = 0.1f;   // small pause so it doesn't overlap the button click

    private void Start()
    {
        StartCoroutine(PlayEntrySound());
    }

    private IEnumerator PlayEntrySound()
    {
        // Realtime = ignores Time.timeScale, so it still plays if a scene starts paused
        yield return new WaitForSecondsRealtime(_delay);

        if (_entrySound != null)
            GetComponent<AudioSource>().PlayOneShot(_entrySound, VolumeSettings.SfxVolume);   // follows the Settings volume
    }
}
