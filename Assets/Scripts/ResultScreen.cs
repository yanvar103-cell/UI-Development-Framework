using UnityEngine;
using TMPro;   // TextMeshPro (Unity's default UI text)

// Put this on any GameObject in the ResultScreen scene.
// Drag your single stats TextMeshPro text into the slot in the Inspector.
public class ResultScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text _statsText;

    private void Start()
    {
        string game = PlayerPrefs.GetString(GameResult.LastGameKey, "Unknown");
        string type = PlayerPrefs.GetString(GameResult.ResultTypeKey, "Score");
        bool won = PlayerPrefs.GetInt(GameResult.WonKey, 0) == 1;

        string resultLine;
        string bestLine;

        if (type == "Time")
        {
            float time = PlayerPrefs.GetFloat(GameResult.LastTimeKey, 0f);
            resultLine = "Your time: " + GameResult.FormatTime(time);

            string bestKey = "BestTime_" + game;
            bestLine = PlayerPrefs.HasKey(bestKey)
                ? "Best time: " + GameResult.FormatTime(PlayerPrefs.GetFloat(bestKey))
                : "Best time: --";
        }
        else
        {
            int score = PlayerPrefs.GetInt(GameResult.LastScoreKey, 0);
            resultLine = "Your score: " + score;
            bestLine = "Best score: " + PlayerPrefs.GetInt("BestScore_" + game, 0);
        }

        // \n = new line, so everything fits in ONE text object
        _statsText.text = (won ? "You Win!" : "You Lose") + "\n" +
                          "STATS:\n" +
                          resultLine + "\n" +
                          bestLine;
    }
}
