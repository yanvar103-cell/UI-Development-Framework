using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Put this on the empty slot after the "=" sign.
// The slot needs an Image with "Raycast Target" ticked, or it can't receive drops.
public class AnswerSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private MathGameManager _manager;
    [SerializeField] private Image _slotImage;          // optional: flashes green/red

    [SerializeField] private Color _correctColor = Color.green;
    [SerializeField] private Color _wrongColor = Color.red;
    private Color _normalColor;

    private void Start()
    {
        if (_slotImage != null) _normalColor = _slotImage.color;
    }

    public void OnDrop(PointerEventData eventData)
    {
        // eventData.pointerDrag = the object being dragged
        if (eventData.pointerDrag == null) return;

        DraggableAnswer answer = eventData.pointerDrag.GetComponent<DraggableAnswer>();
        if (answer == null) return;

        bool correct = _manager.CheckAnswer(answer.Value);
        Flash(correct ? _correctColor : _wrongColor);
    }

    private void Flash(Color color)
    {
        if (_slotImage == null) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine(color));
    }

    private IEnumerator FlashRoutine(Color color)
    {
        _slotImage.color = color;
        yield return new WaitForSeconds(0.3f);
        _slotImage.color = _normalColor;
    }
}
