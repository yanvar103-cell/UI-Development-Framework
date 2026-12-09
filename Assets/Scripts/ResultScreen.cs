using UnityEngine;
using TMPro;   // TextMeshPro (Unity's default UI text)

// Put this on any GameObject in the ResultScreen scene.
// Drag your TextMeshPro texts into the slots in the Inspector.
public class ResultScreen : MonoBehaviour
{
    public TMP_Text titleText;   // "You Win!" / "You Lose"
    public TMP_Text resultText;  // this run's score or time
    public TMP_Text bestText;    // best score or best time

    void Start()
    {
        string game = PlayerPrefs.GetString(GameResult.LastGameKey, "Unknown");
        string type = PlayerPrefs.GetString(GameResult.ResultTypeKey, "Score");
        bool won    = PlayerPrefs.GetInt(GameResult.WonKey, 0) == 1;

        titleText.text = won ? "You Win!" : "You Lose";

        if (type == "Time")
        {
            float time = PlayerPrefs.GetFloat(GameResult.LastTimeKey, 0f);
            resultText.text = game + " time: " + FormatTime(time);

            string bestKey = "BestTime_" + game;
            bestText.text = PlayerPrefs.HasKey(bestKey)
                ? "Best time: " + FormatTime(PlayerPrefs.GetFloat(bestKey))
                : "Best time: --";
        }
        else
        {
            int score = PlayerPrefs.GetInt(GameResult.LastScoreKey, 0);
            resultText.text = game + " score: " + score;
            bestText.text = "Best: " + PlayerPrefs.GetInt("BestScore_" + game, 0);
        }
    }

    // 75.3 seconds -> "01:15.30"
    string FormatTime(float t)
    {
        int minutes = (int)(t / 60);
        float seconds = t % 60;
        return minutes.ToString("00") + ":" + seconds.ToString("00.00");
    }
}
