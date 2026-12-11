using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Put this on the Tile PREFAB (a UI Image). The manager spawns copies into the grid.
// The Image shows the back sprite when hidden and the picture when flipped.
[RequireComponent(typeof(Image))]
public class MemoryTile : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Sprite _backSprite;          // the "hidden" side (orange tile)
    [SerializeField] private float _halfFlipTime = 0.12f; // time to shrink OR grow during a flip
    [SerializeField] private Color _matchedColor = new Color(1f, 1f, 1f, 0.6f); // faded when matched

    // Other scripts can read these, only this script changes them
    public int Id { get; private set; }          // same Id = same picture = a pair
    public bool IsFaceUp { get; private set; }
    public bool IsMatched { get; private set; }

    private Image _image;
    private Sprite _faceSprite;
    private MemoryGameManager _manager;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    // PUBLIC: the manager calls this right after spawning the tile
    public void Setup(int id, Sprite faceSprite, MemoryGameManager manager)
    {
        Id = id;
        _faceSprite = faceSprite;
        _manager = manager;
        IsFaceUp = false;
        IsMatched = false;
        _image.sprite = _backSprite;
    }

    // Interface method (EventSystem calls it when the tile is clicked/tapped)
    public void OnPointerClick(PointerEventData eventData)
    {
        if (IsFaceUp || IsMatched) return;   // ignore clicks on open or finished tiles
        _manager.OnTileClicked(this);        // the manager decides if the flip is allowed
    }

    public void FlipUp()
    {
        IsFaceUp = true;
        StopAllCoroutines();
        StartCoroutine(FlipRoutine(_faceSprite));
    }

    public void FlipDown()
    {
        IsFaceUp = false;
        StopAllCoroutines();
        StartCoroutine(FlipRoutine(_backSprite));
    }

    public void SetMatched()
    {
        IsMatched = true;
        _image.color = _matchedColor;
    }

    // Fake 3D flip: squash the tile to 0 width, swap the picture, stretch back.
    // Only scale is changed, so the Grid Layout Group doesn't fight with it.
    private IEnumerator FlipRoutine(Sprite newSprite)
    {
        yield return ScaleX(1f, 0f);
        _image.sprite = newSprite;
        yield return ScaleX(0f, 1f);
    }

    private IEnumerator ScaleX(float from, float to)
    {
        float t = 0f;
        while (t < _halfFlipTime)
        {
            t += Time.deltaTime;
            float x = Mathf.Lerp(from, to, t / _halfFlipTime);
            transform.localScale = new Vector3(x, 1f, 1f);
            yield return null;   // wait one frame
        }
        transform.localScale = new Vector3(to, 1f, 1f);
    }
}
