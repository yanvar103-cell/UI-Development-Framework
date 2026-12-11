using UnityEngine;
using TMPro;

// Put this on the TextMeshPro text UNDER each game button in the ChooseGame scene.
// In the Inspector: type the game name exactly as used in GameResult ("Game1", "Game2"...)
// and tick "Is Time Game" for games that are judged by best time.
// Shows the stats of the CURRENT profile.
[RequireComponent(typeof(TMP_Text))]
public class GameStatsLabel : MonoBehaviour
{
    [SerializeField] private string _gameName = "Game1";
    [SerializeField] private bool _isTimeGame = false;

    private void Start()
    {
        TMP_Text label = GetComponent<TMP_Text>();

        if (PlayerPrefs.GetInt(ProfileManager.Key("Played_" + _gameName), 0) == 0)
        {
            label.text = "Not played yet";
            return;
        }

        string lastWon = PlayerPrefs.GetInt(ProfileManager.Key("LastWon_" + _gameName), 0) == 1 ? "Win" : "Lose";

        if (_isTimeGame)
        {
            float last = PlayerPrefs.GetFloat(ProfileManager.Key("LastTime_" + _gameName), 0f);
            string bestKey = ProfileManager.Key("BestTime_" + _gameName);
            string best = PlayerPrefs.HasKey(bestKey)
                ? GameResult.FormatTime(PlayerPrefs.GetFloat(bestKey))
                : "--";

            label.text = "Last: " + GameResult.FormatTime(last) + " (" + lastWon + ")\n" +
                         "Best: " + best;
        }
        else
        {
            int last = PlayerPrefs.GetInt(ProfileManager.Key("LastScore_" + _gameName), 0);
            int best = PlayerPrefs.GetInt(ProfileManager.Key("BestScore_" + _gameName), 0);

            label.text = "Last: " + last + " (" + lastWon + ")\n" +
                         "Best: " + best;
        }
    }
}
