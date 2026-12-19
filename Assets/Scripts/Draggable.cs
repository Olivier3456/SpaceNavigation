using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public interface IDragPositionProvider
{
    public float XSize { get; }
    public float XPosition { get; }
}

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IDragPositionProvider
{
    [SerializeField] private RectTransform rectTransform;

    private RectTransform parentRect;
    private Vector2 pointerOffset;

    private List<IDragPositionProvider> dragPositionProviders = new();

    public float XSize => rectTransform.sizeDelta.x;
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
            float currentPosX = rectTransform.localPosition.x;
            float newPosX = localPointer.x + pointerOffset.x;

            // Allowed range, based on which side of each neighbour the image currently is
            float minX = float.NegativeInfinity;
            float maxX = float.PositiveInfinity;

            for (int i = 0; i < dragPositionProviders.Count; i++)
            {
                float otherPosX = dragPositionProviders[i].XPosition;
                float minDistance = (dragPositionProviders[i].XSize * 0.5f) + (XSize * 0.5f);

                if (otherPosX >= currentPosX)
                {
                    maxX = Mathf.Min(maxX, otherPosX - minDistance);
                }
                else
                {
                    minX = Mathf.Max(minX, otherPosX + minDistance);
                }
            }

            newPosX = Mathf.Clamp(newPosX, minX, maxX);

            rectTransform.localPosition = new(newPosX,
                                              rectTransform.localPosition.y,
                                              rectTransform.localPosition.z);
        }
    }
}
