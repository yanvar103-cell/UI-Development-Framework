using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Put this on a Button (or on your Button PREFAB).
// Choose the action in the Inspector - no OnClick setup needed!
//   Load Scene    -> type the scene name, e.g. "ChooseGame"
//   Retry Last Game -> reloads the game the current profile just played
//   Quit          -> closes the game (only works in a build)
[RequireComponent(typeof(Button))]
public class NavigationButton : MonoBehaviour
{
    public enum ButtonAction { LoadScene, RetryLastGame, Quit }

    [SerializeField] private ButtonAction _action = ButtonAction.LoadScene;
    [SerializeField] private string _sceneName = "ChooseGame";   // used only by LoadScene

    private void Awake()
    {
        // Connect the click in code, so the prefab works in every scene
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        switch (_action)
        {
            case ButtonAction.LoadScene:
                SceneManager.LoadScene(_sceneName);
                break;

            case ButtonAction.RetryLastGame:
                string lastGame = PlayerPrefs.GetString(ProfileManager.Key(GameResult.LastGameKey), "");
                SceneManager.LoadScene(lastGame != "" ? lastGame : "ChooseGame");
                break;

            case ButtonAction.Quit:
                Application.Quit();
                Debug.Log("Quit pressed (only works in a built game)");
                break;
        }
    }
}
