using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class FuelTankSeparatorUI : BasePositionProvider, IBeginDragHandler, IDragHandler //, IDragEventSender //, IDragLimitable
{
    private RectTransform parentRect;
    private Vector2 pointerOffset;


    private FuelManager fuelManager;
    private FuelTankSeparator fuelTankSeparator;


    private BasePositionProvider positionProviderLeft;
    private BasePositionProvider positionProviderRight;
   

    public void Init(FuelManager fuelManager, FuelTankSeparator fuelTankSeparator, BasePositionProvider positionProviderLeft, BasePositionProvider positionProviderRight)
    {
        this.fuelManager = fuelManager;
        this.fuelTankSeparator = fuelTankSeparator;
        this.positionProviderLeft = positionProviderLeft;
        this.positionProviderRight = positionProviderRight;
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
            // float currentPosX = rectTransform.localPosition.x;
            float newPosX = localPointer.x + pointerOffset.x;

            float leftBound = positionProviderLeft.RightBound;
            float rightBound = positionProviderRight.LeftBound;

            float newValueAsked = Mathf.InverseLerp(leftBound, rightBound, newPosX);

            // Debug.Log($"left bound: {leftBound}. right bound: {rightBound}. new pos x : {newPosX}. new value asked: {newValueAsked}.");

            if (!fuelManager.TryChangeFuelTankSeparatorValue(fuelTankSeparator, ref newValueAsked))
            {
                return;
            }

            newPosX = Mathf.Lerp(leftBound, rightBound, newValueAsked);

           
            rectTransform.localPosition = new(newPosX,
                                              rectTransform.localPosition.y,
                                              rectTransform.localPosition.z);

            // onPositionChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
