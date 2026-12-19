using UnityEngine;
using UnityEngine.EventSystems;

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    [SerializeField] private RectTransform rectTransform;

    private RectTransform parentRect;
    private Vector2 pointerOffset;


    private void Awake()
    {
        parentRect = rectTransform.parent as RectTransform;
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        // Offset between the clicked point and the image position, so the image doesn't "jump" under the cursor
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, eventData.position, eventData.pressEventCamera, out Vector2 localPointer))
        {
            pointerOffset = rectTransform.localPosition - (Vector3)localPointer;
        }
    }


    public void OnDrag(PointerEventData eventData)
    {
        // Pointer position converted into the parent's local space: independent of the Canvas scale
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, eventData.position, eventData.pressEventCamera, out Vector2 localPointer))
        {
            Vector2 localPointerX = new(localPointer.x, 0f);
            Vector2 pointerOffsetX = new(pointerOffset.x, 0f);
            rectTransform.localPosition = localPointerX + pointerOffsetX;
        }
    }
}
