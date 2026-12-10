using UnityEngine;
using UnityEngine.SceneManagement;

// Static helper, NOT attached to any GameObject.
// Score games call:  GameResult.Finish("Game1", score, won);
// Time games call:   GameResult.FinishWithTime("Game2", seconds, won);
public static class GameResult
{
    public const string LastGameKey  = "LastGame";
    public const string ResultTypeKey = "ResultType";   // "Score" or "Time"
    public const string LastScoreKey = "LastScore";
    public const string LastTimeKey  = "LastTime";
    public const string WonKey       = "Won";

    // Higher score = better
    public static void Finish(string gameName, int score, bool won)
    {
        SaveCommon(gameName, "Score", won);
        PlayerPrefs.SetInt(LastScoreKey, score);
        PlayerPrefs.SetInt("LastScore_" + gameName, score);   // per-game, for ChooseGame screen

        string bestKey = "BestScore_" + gameName;
        if (score > PlayerPrefs.GetInt(bestKey, 0))
            PlayerPrefs.SetInt(bestKey, score);

        SaveAndShowResult();
    }

    // Lower time = better
    public static void FinishWithTime(string gameName, float seconds, bool won)
    {
        SaveCommon(gameName, "Time", won);
        PlayerPrefs.SetFloat(LastTimeKey, seconds);
        PlayerPrefs.SetFloat("LastTime_" + gameName, seconds);   // per-game, for ChooseGame screen

        // Only a WIN can set a best time (losing fast shouldn't count)
        string bestKey = "BestTime_" + gameName;
        if (won && (!PlayerPrefs.HasKey(bestKey) || seconds < PlayerPrefs.GetFloat(bestKey)))
            PlayerPrefs.SetFloat(bestKey, seconds);

        SaveAndShowResult();
    }

    private static void SaveCommon(string gameName, string type, bool won)
    {
        PlayerPrefs.SetString(LastGameKey, gameName);
        PlayerPrefs.SetString(ResultTypeKey, type);
        PlayerPrefs.SetInt(WonKey, won ? 1 : 0);   // PlayerPrefs has no bool, so use 1/0

        // Per-game copies, so each game keeps its own "last game" stats
        PlayerPrefs.SetInt("Played_" + gameName, 1);
        PlayerPrefs.SetInt("LastWon_" + gameName, won ? 1 : 0);
    }

    // Shared helper: 75.3 seconds -> "01:15.30"
    public static string FormatTime(float t)
    {
        int minutes = (int)(t / 60);
        float seconds = t % 60;
        return minutes.ToString("00") + ":" + seconds.ToString("00.00");
    }

    private static void SaveAndShowResult()
    {
        PlayerPrefs.Save();
        SceneManager.LoadScene("ResultScreen");
    }
}
