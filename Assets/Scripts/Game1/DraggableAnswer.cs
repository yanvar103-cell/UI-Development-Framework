using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

// Put this on each answer object (an Image with a TextMeshPro child for the number).
// It needs a CanvasGroup (added automatically).
[RequireComponent(typeof(CanvasGroup))]
public class DraggableAnswer : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private TMP_Text _numberText;   // the child text that shows the number

    // Other scripts can READ the value, but only this script can change it
    public int Value { get; private set; }

    private RectTransform _rectTransform;
    private CanvasGroup _canvasGroup;
    private Canvas _canvas;

    private Transform _homeParent;
    private int _homeSiblingIndex;
    private Vector2 _homePosition;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _canvas = GetComponentInParent<Canvas>();
    }

    // PUBLIC: MathGameManager gives each answer its number
    public void SetValue(int newValue)
    {
        Value = newValue;
        _numberText.text = newValue.ToString();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // Remember where we started, so we can go back
        _homeParent = transform.parent;
        _homeSiblingIndex = transform.GetSiblingIndex();
        _homePosition = _rectTransform.anchoredPosition;

        // Move to the top of the Canvas so it draws above everything
        // (and isn't stuck inside a Layout Group while dragging)
        transform.SetParent(_canvas.transform, true);
        transform.SetAsLastSibling();

        // Let raycasts pass THROUGH this object, so the slot underneath gets OnDrop
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.alpha = 0.8f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Follow the mouse/finger (divide by scaleFactor so it works with Canvas Scaler)
        _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Unity calls the slot's OnDrop BEFORE this, so the answer is already checked.
        // Either way, the answer goes back to its place (it gets a new number if correct).
        ReturnHome();
    }

    private void ReturnHome()
    {
        transform.SetParent(_homeParent, false);
        transform.SetSiblingIndex(_homeSiblingIndex);
        _rectTransform.anchoredPosition = _homePosition;

        _canvasGroup.blocksRaycasts = true;
        _canvasGroup.alpha = 1f;
    }
}
