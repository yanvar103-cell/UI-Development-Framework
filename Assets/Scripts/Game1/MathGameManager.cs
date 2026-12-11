using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Put this on an empty GameObject "MathGameManager" in the Game1 scene.
// Solve as many math problems (+ - × ÷) as you can before the timer runs out.
public class MathGameManager : MonoBehaviour
{
    [Header("Problem texts")]
    [SerializeField] private TMP_Text _numberAText;    // first number
    [SerializeField] private TMP_Text _numberBText;    // second number
    [SerializeField] private TMP_Text _operatorText;   // shows + - × ÷

    [Header("Answer objects (drag all of them here)")]
    [SerializeField] private DraggableAnswer[] _answers;

    [Header("HUD")]
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _instructionText;   // tells the player how to win

    [Header("Settings")]
    [SerializeField] private float _timeLimit = 60f;
    [SerializeField] private int _minNumber = 1;
    [SerializeField] private int _maxNumber = 10;
    [SerializeField] private float _wrongPenaltySeconds = 2f;   // set to 0 for no penalty
    [SerializeField] private int _winScore = 10;                // score needed to count as a "win"
    [SerializeField] private int _wrongAnswerRange = 5;         // wrong answers are at most this far from the correct one

    [Header("Operations (tick which ones can appear)")]
    [SerializeField] private bool _useAddition = true;
    [SerializeField] private bool _useSubtraction = true;
    [SerializeField] private bool _useMultiplication = true;
    [SerializeField] private bool _useDivision = true;
    [SerializeField] private int _maxMultiplyNumber = 10;       // × and ÷ use smaller numbers

    [Header("Sounds (all optional)")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _correctSound;
    [SerializeField] private AudioClip _wrongSound;
    [SerializeField] private AudioClip _winSound;
    [SerializeField] private AudioClip _loseSound;
    [SerializeField] private float _endDelay = 1f;              // wait before result screen (lets end sound play)

    private int _correctAnswer;
    private int _score;
    private float _timeLeft;
    private bool _finished;

    private void Start()
    {
        _timeLeft = _timeLimit;
        ShowInstruction();
        NewProblem();
        UpdateHUD();
    }

    private void Update()
    {
        if (_finished) return;

        _timeLeft -= Time.deltaTime;
        if (_timeLeft <= 0f)
        {
            _timeLeft = 0f;
            StartCoroutine(EndGame());
        }
        UpdateHUD();
    }

    // PUBLIC: AnswerSlot calls this when an answer is dropped. Returns true if correct.
    public bool CheckAnswer(int value)
    {
        if (_finished) return false;

        if (value == _correctAnswer)
        {
            _score++;
            PlaySound(_correctSound);
            NewProblem();
            UpdateHUD();
            return true;
        }

        PlaySound(_wrongSound);
        _timeLeft -= _wrongPenaltySeconds;
        UpdateHUD();
        return false;
    }

    private void NewProblem()
    {
        // Collect the operations that are switched on
        List<char> ops = new List<char>();
        if (_useAddition) ops.Add('+');
        if (_useSubtraction) ops.Add('-');
        if (_useMultiplication) ops.Add('*');
        if (_useDivision) ops.Add('/');
        if (ops.Count == 0) ops.Add('+');    // safety: nothing ticked -> addition

        char op = ops[Random.Range(0, ops.Count)];
        int a, b;

        switch (op)
        {
            case '-':
                // Make sure a >= b so the answer is never negative
                a = Random.Range(_minNumber, _maxNumber + 1);   // max is exclusive for ints, so +1
                b = Random.Range(_minNumber, a + 1);
                _correctAnswer = a - b;
                _operatorText.text = "-";
                break;

            case '*':
                a = Random.Range(1, _maxMultiplyNumber + 1);
                b = Random.Range(1, _maxMultiplyNumber + 1);
                _correctAnswer = a * b;
                _operatorText.text = "×";
                break;

            case '/':
                // Build it backwards so it always divides evenly: (b × answer) ÷ b = answer
                b = Random.Range(1, _maxMultiplyNumber + 1);
                _correctAnswer = Random.Range(1, _maxMultiplyNumber + 1);
                a = b * _correctAnswer;
                _operatorText.text = "÷";
                break;

            default: // '+'
                a = Random.Range(_minNumber, _maxNumber + 1);
                b = Random.Range(_minNumber, _maxNumber + 1);
                _correctAnswer = a + b;
                _operatorText.text = "+";
                break;
        }

        _numberAText.text = a.ToString();
        _numberBText.text = b.ToString();

        // Build a list of unique numbers: 1 correct + wrong ones close to it
        List<int> values = new List<int> { _correctAnswer };
        int safety = 0; //safety is for that case when bags are a lot of, answer is close to 0 and while can't reach _answers.Length!
        while (values.Count < _answers.Length && safety < 1000)
        {
            safety++; //while loop can run max 1000 times
            // +1 because Random.Range with ints never returns the max value
            int wrong = _correctAnswer + Random.Range(-_wrongAnswerRange, _wrongAnswerRange + 1);
            if (wrong >= 0 && !values.Contains(wrong))
                values.Add(wrong);
        }

        // Backup: if the range was too small to fill every bag,
        // add the next unused numbers above the answer so no bag is left empty
        int next = _correctAnswer + 1;
        while (values.Count < _answers.Length)
        {
            if (!values.Contains(next))
                values.Add(next);
            next++;
        }

        // Shuffle so the correct answer isn't always in the first spot
        for (int i = 0; i < values.Count; i++)
        {
            int r = Random.Range(i, values.Count);
            int temp = values[i];
            values[i] = values[r];
            values[r] = temp;
        }

        for (int i = 0; i < _answers.Length; i++)
            _answers[i].SetValue(values[i]);
    }

    private void ShowInstruction()
    {
        if (_instructionText == null) return;   // instruction is optional

        _instructionText.text =
            "Drag the correct answer to the empty slot!\n" +
            "Solve " + _winScore + " problems in " + Mathf.CeilToInt(_timeLimit) + " seconds to win.";

        if (_wrongPenaltySeconds > 0f)
            _instructionText.text += "\nWrong answer: -" + _wrongPenaltySeconds + " seconds";
    }

    private void UpdateHUD()
    {
        _scoreText.text = "Score: " + _score;
        _timerText.text = Mathf.CeilToInt(_timeLeft).ToString();
    }

    private IEnumerator EndGame()
    {
        _finished = true;                    // stops the timer and answer checks
        bool won = _score >= _winScore;
        PlaySound(won ? _winSound : _loseSound);

        // Wait so the sound can play; loading a scene would cut it off
        yield return new WaitForSeconds(_endDelay);

        GameResult.Finish("Game1", _score, won);
    }

    private void PlaySound(AudioClip clip)
    {
        if (_audioSource != null && clip != null)
            _audioSource.PlayOneShot(clip, VolumeSettings.SfxVolume);   // uses the volume from Settings
    }
}
