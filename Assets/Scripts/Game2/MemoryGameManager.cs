using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Put this on an empty GameObject "MemoryGameManager" in the Game2 scene.
// Find all pairs before the timer runs out. Best result = fastest time.
public class MemoryGameManager : MonoBehaviour
{
    [Header("Grid")]
    [SerializeField] private MemoryTile _tilePrefab;
    [SerializeField] private GridLayoutGroup _grid;      // the panel with Grid Layout Group
    [SerializeField] private int _columns = 6;
    [SerializeField] private int _rows = 4;              // columns × rows must be EVEN
    [SerializeField] private Sprite[] _faceSprites;      // pictures; need at least (columns × rows) / 2

    [Header("HUD")]
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _flipsText;
    [SerializeField] private TMP_Text _instructionText;  // optional

    [Header("Settings")]
    [SerializeField] private float _timeLimit = 120f;
    [SerializeField] private float _mismatchDelay = 0.8f; // how long wrong tiles stay open
    [SerializeField] private float _endDelay = 1f;        // wait before result screen (lets win sound play)

    [Header("Sounds (all optional)")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _flipSound;
    [SerializeField] private AudioClip _matchSound;
    [SerializeField] private AudioClip _mismatchSound;
    [SerializeField] private AudioClip _winSound;
    [SerializeField] private AudioClip _loseSound;

    private MemoryTile _firstTile;   // first open tile of the current try
    private int _totalPairs;
    private int _pairsFound;
    private int _flips;
    private float _timeLeft;
    private bool _busy;              // true while two tiles are being checked (blocks clicks)
    private bool _finished;

    private void Start()
    {
        _totalPairs = (_columns * _rows) / 2;

        // Check the setup before building anything
        if ((_columns * _rows) % 2 != 0)
        {
            Debug.LogError("Columns × Rows must be an even number!");
            enabled = false;
            return;
        }
        if (_faceSprites.Length < _totalPairs)
        {
            Debug.LogError("Need at least " + _totalPairs + " face sprites, but only " + _faceSprites.Length + " assigned!");
            enabled = false;
            return;
        }

        _timeLeft = _timeLimit;
        BuildGrid();
        ShowInstruction();
        UpdateHUD();
    }

    private void Update()
    {
        if (_finished) return;

        _timeLeft -= Time.deltaTime;
        if (_timeLeft <= 0f)
        {
            _timeLeft = 0f;
            StartCoroutine(EndGame(false));
        }
        UpdateHUD();
    }

    private void BuildGrid()
    {
        // Tell the Grid Layout Group how many columns to use
        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _grid.constraintCount = _columns;

        // Pick random pictures for this round (if you have more sprites than pairs)
        List<int> spriteIndexes = new List<int>();
        for (int i = 0; i < _faceSprites.Length; i++)
            spriteIndexes.Add(i);
        Shuffle(spriteIndexes);

        // Every chosen picture goes in TWICE -> pairs
        List<int> tileIds = new List<int>();
        for (int i = 0; i < _totalPairs; i++)
        {
            tileIds.Add(spriteIndexes[i]);
            tileIds.Add(spriteIndexes[i]);
        }
        Shuffle(tileIds);

        // Spawn the tiles; the Grid Layout Group places them automatically
        foreach (int id in tileIds)
        {
            MemoryTile tile = Instantiate(_tilePrefab, _grid.transform);
            tile.Setup(id, _faceSprites[id], this);
        }
    }

    // PUBLIC: MemoryTile calls this when it is clicked
    public void OnTileClicked(MemoryTile tile)
    {
        if (_busy || _finished) return;

        tile.FlipUp();
        _flips++;
        PlaySound(_flipSound);
        UpdateHUD();

        if (_firstTile == null)
        {
            _firstTile = tile;                       // first tile of the pair: just wait
        }
        else
        {
            StartCoroutine(CheckPair(_firstTile, tile));
            _firstTile = null;
        }
    }

    private IEnumerator CheckPair(MemoryTile a, MemoryTile b)
    {
        _busy = true;

        // Let the flip animation finish so the player sees the second picture
        yield return new WaitForSeconds(0.3f);

        // Time could run out during that wait; then the game is already over
        if (_finished) yield break;

        if (a.Id == b.Id)
        {
            a.SetMatched();
            b.SetMatched();
            _pairsFound++;
            PlaySound(_matchSound);

            if (_pairsFound == _totalPairs)
            {
                StartCoroutine(EndGame(true));
                yield break;                         // stop here; game is over
            }
        }
        else
        {
            PlaySound(_mismatchSound);
            yield return new WaitForSeconds(_mismatchDelay);
            a.FlipDown();
            b.FlipDown();
        }

        _busy = false;
    }

    private IEnumerator EndGame(bool won)
    {
        _finished = true;                            // stops the timer and clicks
        PlaySound(won ? _winSound : _loseSound);

        float timeUsed = _timeLimit - _timeLeft;

        // Wait so the sound can play; loading a scene would cut it off
        yield return new WaitForSeconds(_endDelay);

        GameResult.FinishWithTime("Game2", timeUsed, won);
    }

    private void PlaySound(AudioClip clip)
    {
        if (_audioSource != null && clip != null)
            _audioSource.PlayOneShot(clip, VolumeSettings.SfxVolume);   // uses the volume from Settings
    }

    private void ShowInstruction()
    {
        if (_instructionText == null) return;

        _instructionText.text =
            "Flip two tiles to find matching pairs!\n" +
            "Find all " + _totalPairs + " pairs before the time runs out.";
    }

    private void UpdateHUD()
    {
        int seconds = Mathf.CeilToInt(_timeLeft);
        _timerText.text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        _flipsText.text = "Flips: " + _flips;
    }

    // Fisher–Yates shuffle (same as Game1). <T> = works for a list of ANY type.
    private void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int r = Random.Range(i, list.Count);
            T temp = list[i];
            list[i] = list[r];
            list[r] = temp;
        }
    }
}
