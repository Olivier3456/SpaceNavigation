using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FuelTankSeparatorUI : BasePositionProvider, IBeginDragHandler, IDragHandler //, IDragEventSender //, IDragLimitable
{
    private RectTransform parentRect;
    private Vector2 pointerOffset;


    private FuelManager fuelManager;
    private FuelTankSeparator fuelTankSeparator;


    public void Init(FuelManager fuelManager, FuelTankSeparator fuelTankSeparator)
    {
        this.fuelManager = fuelManager;
        this.fuelTankSeparator = fuelTankSeparator;

        float xPosition = GaugeUiConverter.Instance.GaugeValueToUIPosition(fuelTankSeparator.Value);
        float yPosition = GaugeUiConverter.Instance.UiYPosition;

        rectTransform.localPosition = new(xPosition, yPosition);
    }


    private void Start()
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
            float newPosX = localPointer.x + pointerOffset.x;

            float newValueAsked = GaugeUiConverter.Instance.UiPositionToGaugeValue(newPosX);

            if (!fuelManager.TryChangeFuelTankSeparatorValue(fuelTankSeparator, ref newValueAsked))
            {
                return;
            }

            newPosX = GaugeUiConverter.Instance.GaugeValueToUIPosition(newValueAsked);

            rectTransform.localPosition = new(newPosX,
                                              rectTransform.localPosition.y,
                                              rectTransform.localPosition.z);

            // onPositionChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
