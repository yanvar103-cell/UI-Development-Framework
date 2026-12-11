using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum PipeType { Empty, Straight, Corner, Start, End }

// Put this on the Tile PREFAB.
// Prefab: root Image (cell background, Raycast Target ON) + child Image "Pipe" (Raycast Target OFF).
// Only the child "Pipe" image rotates, so the Grid Layout Group isn't affected.
public class PipeTile : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image _pipeImage;          // the child image that shows the pipe
    [SerializeField] private float _rotateTime = 0.12f; // how long one 90° turn takes

    // Openings are stored as bits: Up = 1, Right = 2, Down = 4, Left = 8
    // These are the openings of each sprite when it is NOT rotated:
    private const int StraightBase = 1 | 4;   // vertical: Up + Down
    private const int CornerBase   = 1 | 2;   // Up + Right
    private const int EndBase      = 1;       // Start / End: one opening, Up

    public PipeType Type { get; private set; }
    public int Rotation { get; private set; }        // number of 90° clockwise turns (0-3)
    public bool IsFilled { get; private set; }
    public Vector2Int GridPos { get; private set; }  // x = column, y = row (0 = top)

    private PipeGameManager _manager;

    // PUBLIC: the manager calls this right after spawning the tile
    public void Setup(PipeType type, int rotation, Vector2Int gridPos, PipeGameManager manager)
    {
        Type = type;
        Rotation = rotation;
        GridPos = gridPos;
        _manager = manager;

        if (type == PipeType.Empty)
        {
            _pipeImage.enabled = false;   // empty cell: show only the background
            return;
        }

        _pipeImage.transform.localRotation = Quaternion.Euler(0f, 0f, TargetAngle());
        SetFilled(type == PipeType.Start); // the start is always full of water
    }

    public bool CanRotate
    {
        get { return Type == PipeType.Straight || Type == PipeType.Corner; }
    }

    // Interface method: EventSystem calls it when the tile is clicked
    public void OnPointerClick(PointerEventData eventData)
    {
        if (!CanRotate) return;
        _manager.OnTileClicked(this);
    }

    // PUBLIC: the manager calls this when the click is allowed
    public void RotateClockwise()
    {
        Rotation = (Rotation + 1) % 4;   // % 4 = after 3 comes 0 again
        StopAllCoroutines();
        StartCoroutine(RotateRoutine());
    }

    // Which sides are open right now (base openings turned "Rotation" times)
    public int GetOpenings()
    {
        int openings;
        switch (Type)
        {
            case PipeType.Straight: openings = StraightBase; break;
            case PipeType.Corner:   openings = CornerBase; break;
            case PipeType.Start:
            case PipeType.End:      openings = EndBase; break;
            default: return 0;      // Empty has no openings
        }

        for (int i = 0; i < Rotation; i++)
            openings = RotateMask(openings);
        return openings;
    }

    // One clockwise turn: Up->Right, Right->Down, Down->Left, Left->Up
    public static int RotateMask(int mask)
    {
        return ((mask << 1) | (mask >> 3)) & 15;
    }

    // How many turns make the base openings match "wanted" (used when building the level)
    public static int FindRotation(PipeType type, int wanted)
    {
        int mask = type == PipeType.Straight ? StraightBase
                 : type == PipeType.Corner ? CornerBase
                 : EndBase;

        for (int r = 0; r < 4; r++)
        {
            if (mask == wanted) return r;
            mask = RotateMask(mask);
        }
        return 0;
    }

    // PUBLIC: show the pipe with or without water
    public void SetFilled(bool filled)
    {
        IsFilled = filled;
        if (Type == PipeType.Empty) return;

        Sprite filledSprite = _manager.GetSprite(Type, true);
        if (filled && filledSprite != null)
        {
            _pipeImage.sprite = filledSprite;
            _pipeImage.color = Color.white;
        }
        else
        {
            _pipeImage.sprite = _manager.GetSprite(Type, false);
            // No "filled" sprite assigned? Then just color the pipe blue
            _pipeImage.color = filled ? _manager.WaterColor : Color.white;
        }
    }

    // Unity's Z rotation goes counter-clockwise, so clockwise turns are negative
    private float TargetAngle()
    {
        return _manager.GetAngleOffset(Type) - 90f * Rotation;
    }

    private IEnumerator RotateRoutine()
    {
        Quaternion from = _pipeImage.transform.localRotation;
        Quaternion to = Quaternion.Euler(0f, 0f, TargetAngle());

        float t = 0f;
        while (t < _rotateTime)
        {
            t += Time.deltaTime;   // follows Time.timeScale, so it freezes during pause
            _pipeImage.transform.localRotation = Quaternion.Slerp(from, to, t / _rotateTime);
            yield return null;
        }
        _pipeImage.transform.localRotation = to;
    }
}
