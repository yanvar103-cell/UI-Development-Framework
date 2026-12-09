using UnityEngine;
using TMPro;

// EXAMPLE minigame (Game1): click a button as many times as you can in 10 seconds.
// Scene setup: a Button whose OnClick calls ClickerGame.OnClick(),
// plus two TextMeshPro texts for score and timer.
public class ClickerGame : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timerText;
    public float timeLimit = 10f;
    public int winScore = 30;

    int score;
    float timeLeft;
    bool finished;

    void Start()
    {
        timeLeft = timeLimit;
        UpdateUI();
    }

    void Update()
    {
        if (finished) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            finished = true;
            GameResult.Finish("Game1", score, score >= winScore);
            return;
        }
        UpdateUI();
    }

    public void OnClick()
    {
        if (finished) return;
        score++;
        UpdateUI();
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }
}
