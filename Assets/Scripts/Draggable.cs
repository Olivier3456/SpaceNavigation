using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public interface IDragPositionProvider
{
    public Vector2 Size { get; }
    public float XPosition { get; }
}

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IDragPositionProvider
{
    [SerializeField] private RectTransform rectTransform;

    private RectTransform parentRect;
    private Vector2 pointerOffset;

    private List<IDragPositionProvider> dragPositionProviders = new();

    public Vector2 Size => rectTransform.sizeDelta;
    public float XPosition => rectTransform.localPosition.x;


    private void Awake()
    {
        parentRect = rectTransform.parent as RectTransform;
    }


    private void Start()
    {
        IDragPositionProvider[] allDragPositionProviders = parentRect.GetComponentsInChildren<IDragPositionProvider>();

        if (allDragPositionProviders.Length == 1)
        {
            Debug.LogWarning("Only this IDragPositionProvider is attached on this GameObject.");
        }
        else if (allDragPositionProviders.Length > 1)
        {
            for (int i = 0; i < allDragPositionProviders.Length; i++)
            {
                if (allDragPositionProviders[i] != this as IDragPositionProvider)
                {
                    dragPositionProviders.Add(allDragPositionProviders[i]);
                }
            }
            Debug.Log($"Found {dragPositionProviders.Count} other IDragPositionProviders on this GameObject.");
        }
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
            Vector2 currentPos = rectTransform.localPosition;
            Vector2 newPos = localPointerX + pointerOffsetX;

            for (int i = 0; i < dragPositionProviders.Count; i++)
            {
                Vector2 myBounds = new(newPos.x - (Size.x * 0.5f),
                                       newPos.x + (Size.x * 0.5f));

                Vector2 otherObjectBounds = new(dragPositionProviders[i].XPosition - (dragPositionProviders[i].Size.x * 0.5f),
                                                dragPositionProviders[i].XPosition + (dragPositionProviders[i].Size.x * 0.5f));

                // Images ovelapping.
                if (myBounds.x < otherObjectBounds.y && myBounds.y > otherObjectBounds.x)
                {
                    return;
                }

                if (currentPos.x < dragPositionProviders[i].XPosition && newPos.x > dragPositionProviders[i].XPosition)
                {
                    return;
                }
                if (currentPos.x > dragPositionProviders[i].XPosition && newPos.x < dragPositionProviders[i].XPosition)
                {
                    return;
                }
            }

            rectTransform.localPosition = newPos;
        }
    }
}
