using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Put this on an empty GameObject "PipeGameManager" in the Game3 scene.
// Rotate the pipes so water flows from the start to the end. Best result = fastest time.
public class PipeGameManager : MonoBehaviour
{
    [Header("Grid")]
    [SerializeField] private PipeTile _tilePrefab;
    [SerializeField] private GridLayoutGroup _grid;
    [SerializeField] private int _columns = 6;
    [SerializeField] private int _rows = 5;
    [SerializeField] private bool _addDecoyPipes = false;   // extra random pipes on empty cells (harder)

    [Header("Sprites (filled ones are optional: without them pipes are tinted Water Color)")]
    [SerializeField] private Sprite _straightSprite;
    [SerializeField] private Sprite _straightFilledSprite;
    [SerializeField] private Sprite _cornerSprite;
    [SerializeField] private Sprite _cornerFilledSprite;
    [SerializeField] private Sprite _startSprite;
    [SerializeField] private Sprite _endSprite;
    [SerializeField] private Sprite _endFilledSprite;
    [SerializeField] private Color _waterColor = new Color(0.3f, 0.7f, 1f);

    [Header("Sprite angle offsets (if a sprite is drawn differently, try 90, 180 or 270)")]
    [SerializeField] private float _straightAngleOffset = 0f;   // expected: vertical pipe
    [SerializeField] private float _cornerAngleOffset = 0f;     // expected: connects Up + Right
    [SerializeField] private float _endAngleOffset = 0f;        // expected: Start/End opening points Up

    [Header("HUD")]
    [SerializeField] private TMP_Text _timerText;
    [SerializeField] private TMP_Text _rotationsText;
    [SerializeField] private TMP_Text _instructionText;   // optional

    [Header("Settings")]
    [SerializeField] private float _timeLimit = 90f;
    [SerializeField] private float _endDelay = 1f;        // wait before result screen (lets end sound play)

    [Header("Sounds (all optional)")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _rotateSound;
    [SerializeField] private AudioClip _flowSound;        // when water reaches new pipes
    [SerializeField] private AudioClip _winSound;
    [SerializeField] private AudioClip _loseSound;

    public Color WaterColor { get { return _waterColor; } }

    // Directions in the same order as the bits: Up = 1, Right = 2, Down = 4, Left = 8
    private static readonly Vector2Int[] Directions =
    {
        new Vector2Int(0, -1),   // Up    (row 0 is the TOP row)
        new Vector2Int(1, 0),    // Right
        new Vector2Int(0, 1),    // Down
        new Vector2Int(-1, 0),   // Left
    };

    private PipeTile[,] _tiles;
    private Vector2Int _startPos;
    private Vector2Int _endPos;
    private int _pipeCount;      // all tiles that are not Empty
    private int _filledCount;
    private int _rotations;
    private float _timeLeft;
    private bool _finished;

    private void Start()
    {
        _timeLeft = _timeLimit;
        BuildLevel();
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

    // ---------- Building the level ----------

    private void BuildLevel()
    {
        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _grid.constraintCount = _columns;

        // 1) Start on the left edge, end on the right edge
        _startPos = new Vector2Int(0, Random.Range(0, _rows));
        _endPos = new Vector2Int(_columns - 1, Random.Range(0, _rows));

        // 2) Find a random path between them
        List<Vector2Int> path = new List<Vector2Int>();
        bool[,] visited = new bool[_columns, _rows];
        FindPath(_startPos, path, visited);

        // 3) Decide the piece and its CORRECT rotation for every path cell
        PipeType[,] types = new PipeType[_columns, _rows];   // everything starts as Empty
        int[,] rotations = new int[_columns, _rows];

        for (int i = 0; i < path.Count; i++)
        {
            Vector2Int cell = path[i];
            int wanted = 0;   // which sides this cell must open
            if (i > 0) wanted |= DirectionBit(cell, path[i - 1]);
            if (i < path.Count - 1) wanted |= DirectionBit(cell, path[i + 1]);

            PipeType type;
            if (i == 0) type = PipeType.Start;
            else if (i == path.Count - 1) type = PipeType.End;
            else if (wanted == (1 | 4) || wanted == (2 | 8)) type = PipeType.Straight;  // opposite sides
            else type = PipeType.Corner;

            types[cell.x, cell.y] = type;
            rotations[cell.x, cell.y] = PipeTile.FindRotation(type, wanted);
        }

        // 4) Scramble: random rotation for every pipe the player can turn
        for (int y = 0; y < _rows; y++)
        {
            for (int x = 0; x < _columns; x++)
            {
                if (types[x, y] == PipeType.Empty && _addDecoyPipes)
                    types[x, y] = Random.value < 0.5f ? PipeType.Straight : PipeType.Corner;

                if (types[x, y] == PipeType.Straight || types[x, y] == PipeType.Corner)
                    rotations[x, y] = Random.Range(0, 4);
            }
        }

        // 5) Spawn tiles row by row (the Grid Layout Group fills left->right, top->bottom)
        _tiles = new PipeTile[_columns, _rows];
        _pipeCount = 0;
        for (int y = 0; y < _rows; y++)
        {
            for (int x = 0; x < _columns; x++)
            {
                PipeTile tile = Instantiate(_tilePrefab, _grid.transform);
                tile.Setup(types[x, y], rotations[x, y], new Vector2Int(x, y), this);
                _tiles[x, y] = tile;
                if (types[x, y] != PipeType.Empty) _pipeCount++;
            }
        }

        // 6) The scramble could be solved by luck: turn random pipes until it isn't
        int safety = 0;
        while (UpdateWater() && safety < 100)
        {
            safety++;
            Vector2Int cell = path[Random.Range(1, path.Count - 1)];
            if (_tiles[cell.x, cell.y].CanRotate)
                _tiles[cell.x, cell.y].RotateClockwise();
        }
    }

    // Random depth-first search: try neighbours in random order until the end is found.
    // Visited cells stay visited, so it never checks a cell twice.
    private bool FindPath(Vector2Int cell, List<Vector2Int> path, bool[,] visited)
    {
        path.Add(cell);
        visited[cell.x, cell.y] = true;
        if (cell == _endPos) return true;

        List<Vector2Int> dirs = new List<Vector2Int>(Directions);
        Shuffle(dirs);

        foreach (Vector2Int dir in dirs)
        {
            Vector2Int next = cell + dir;
            if (IsInside(next) && !visited[next.x, next.y] && FindPath(next, path, visited))
                return true;
        }

        path.RemoveAt(path.Count - 1);   // dead end: step back
        return false;
    }

    // ---------- Water ----------

    // Fills every pipe connected to the start. Returns true if the puzzle is solved.
    private bool UpdateWater()
    {
        bool[,] wet = new bool[_columns, _rows];
        Queue<Vector2Int> queue = new Queue<Vector2Int>();   // breadth-first search (flood fill)
        queue.Enqueue(_startPos);
        wet[_startPos.x, _startPos.y] = true;

        while (queue.Count > 0)
        {
            Vector2Int cell = queue.Dequeue();
            int openings = _tiles[cell.x, cell.y].GetOpenings();

            for (int d = 0; d < 4; d++)
            {
                int bit = 1 << d;                              // 1, 2, 4, 8
                if ((openings & bit) == 0) continue;           // no opening on this side

                Vector2Int next = cell + Directions[d];
                if (!IsInside(next) || wet[next.x, next.y]) continue;

                // The neighbour must have an opening on the side facing us
                int opposite = 1 << ((d + 2) % 4);
                if ((_tiles[next.x, next.y].GetOpenings() & opposite) == 0) continue;

                wet[next.x, next.y] = true;
                queue.Enqueue(next);
            }
        }

        // Show the result and count filled pipes
        int filled = 0;
        for (int y = 0; y < _rows; y++)
        {
            for (int x = 0; x < _columns; x++)
            {
                if (_tiles[x, y].Type == PipeType.Empty) continue;
                _tiles[x, y].SetFilled(wet[x, y]);
                if (wet[x, y]) filled++;
            }
        }

        if (filled > _filledCount && !_finished) PlaySound(_flowSound);
        _filledCount = filled;

        // Win: water reaches the end AND flows through every pipe
        // (with decoys, not every pipe can be filled, so reaching the end is enough)
        bool endReached = wet[_endPos.x, _endPos.y];
        bool allFilled = filled == _pipeCount;
        return endReached && (allFilled || _addDecoyPipes);
    }

    // ---------- Player input ----------

    // PUBLIC: PipeTile calls this when it is clicked
    public void OnTileClicked(PipeTile tile)
    {
        if (_finished) return;

        tile.RotateClockwise();
        _rotations++;
        PlaySound(_rotateSound);
        UpdateHUD();

        if (UpdateWater())
            StartCoroutine(EndGame(true));
    }

    private IEnumerator EndGame(bool won)
    {
        _finished = true;                            // stops the timer and clicks
        PlaySound(won ? _winSound : _loseSound);

        float timeUsed = _timeLimit - _timeLeft;

        // Wait so the sound can play; loading a scene would cut it off
        yield return new WaitForSeconds(_endDelay);

        GameResult.FinishWithTime("Game3", timeUsed, won);
    }

    // ---------- Helpers ----------

    // PUBLIC: PipeTile asks which sprite to show
    public Sprite GetSprite(PipeType type, bool filled)
    {
        switch (type)
        {
            case PipeType.Straight: return filled ? _straightFilledSprite : _straightSprite;
            case PipeType.Corner:   return filled ? _cornerFilledSprite : _cornerSprite;
            case PipeType.Start:    return _startSprite;
            case PipeType.End:      return filled ? _endFilledSprite : _endSprite;
            default: return null;
        }
    }

    // PUBLIC: PipeTile asks how much to turn the sprite so it matches the expected direction
    public float GetAngleOffset(PipeType type)
    {
        switch (type)
        {
            case PipeType.Straight: return _straightAngleOffset;
            case PipeType.Corner:   return _cornerAngleOffset;
            default:                return _endAngleOffset;   // Start and End
        }
    }

    // Which bit (side) of "from" points toward the neighbour "to"
    private int DirectionBit(Vector2Int from, Vector2Int to)
    {
        Vector2Int diff = to - from;
        for (int d = 0; d < 4; d++)
            if (Directions[d] == diff) return 1 << d;
        return 0;
    }

    private bool IsInside(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < _columns && cell.y >= 0 && cell.y < _rows;
    }

    private void PlaySound(AudioClip clip)
    {
        if (_audioSource != null && clip != null)
            _audioSource.PlayOneShot(clip, VolumeSettings.SfxVolume);   // uses the volume from Settings
    }

    private void ShowInstruction()
    {
        if (_instructionText == null) return;

        _instructionText.text = "Click the pipes to rotate them!\n" +
            (_addDecoyPipes
                ? "Lead the water from the start to the end."
                : "Lead the water from the start to the end through EVERY pipe.");
    }

    private void UpdateHUD()
    {
        int seconds = Mathf.CeilToInt(_timeLeft);
        _timerText.text = (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        _rotationsText.text = "Rotations: " + _rotations;
    }

    // Fisher–Yates shuffle (same as Game1 and Game2)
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
