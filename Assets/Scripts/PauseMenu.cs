using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on any GameObject in EVERY game scene (Game1, Game2, Game3).
// UI: a Pause button (always visible) and a PausePanel that covers the whole screen.
// Buttons: Pause -> Pause(), Resume -> Resume(), Restart -> Restart(),
//          Menu -> SceneLoader.LoadChooseGame (from your SceneLoader object)
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _pausePanel;   // the panel with Resume / Restart / Menu
    [SerializeField] private GameObject _pauseButton;  // hidden while paused (optional)

    public bool IsPaused { get; private set; }

    private void Start()
    {
        Resume();   // make sure every game starts unpaused, with the panel hidden
    }

    // PUBLIC: Pause button
    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;              // freezes Time.deltaTime -> timers, animations, WaitForSeconds stop
        _pausePanel.SetActive(true);      // the panel also blocks clicks/drags on the game behind it
        if (_pauseButton != null) _pauseButton.SetActive(false);
    }

    // PUBLIC: Resume button
    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;              // normal speed again
        _pausePanel.SetActive(false);
        if (_pauseButton != null) _pauseButton.SetActive(true);
    }

    // PUBLIC: Restart button, reloads the current game from the beginning
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Runs when this scene is closed (Restart, Menu, any scene change).
    // Time.timeScale is GLOBAL: if we left while paused, the next scene would be frozen too!
    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
