using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on an empty GameObject (e.g. "SceneLoader") in EVERY scene.
// Then in each Button's OnClick() list, drag in that GameObject and pick a method.
public class SceneLoader : MonoBehaviour
{
    // Generic: type the scene name in the Button's OnClick field
    /*public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
    */

    // Shortcuts, so you don't have to type names on every button
    public void LoadTitle() { SceneManager.LoadScene("TitleScreen"); }
    public void LoadProfile() { SceneManager.LoadScene("ProfileScreen"); }
    public void LoadSettings() { SceneManager.LoadScene("Settings"); }
    public void LoadChooseGame() { SceneManager.LoadScene("ChooseGame"); }
    public void LoadGame1() { SceneManager.LoadScene("Game1"); }
    public void LoadGame2() { SceneManager.LoadScene("Game2"); }
    public void LoadGame3() { SceneManager.LoadScene("Game3"); }
    public void LoadResult() { SceneManager.LoadScene("ResultScreen"); }

    // RETRY button: reloads the game that was just played (by the current profile).
    // Works because the name passed to GameResult.Finish("Game1", ...)
    // is the same as the scene name.
    public void RetryLastGame()
    {
        string lastGame = PlayerPrefs.GetString(ProfileManager.Key(GameResult.LastGameKey), "");

        if (lastGame == "")
        {
            // Nothing saved yet (e.g. you opened ResultScreen directly in the editor)
            Debug.LogWarning("No last game saved, going to ChooseGame instead");
            SceneManager.LoadScene("ChooseGame");
            return;
        }

        SceneManager.LoadScene(lastGame);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit pressed (only works in a built game)");
    }
}
