using UnityEngine;
using System;
using UnityEngine.UI;

public class FuelImage : MonoBehaviour
{
    [SerializeField] private Image image;

    private IDragPositionProvider dragPositionProviderLeft;
    private IDragPositionProvider dragPositionProviderRight;

    // private FuelManager fuelManager;
    private FuelTank fuelTank;


    private float totalFieldX;


    public void Init(IDragPositionProvider dragPositionProviderLeft,
                     IDragPositionProvider dragPositionProviderRight,
                     float totalFieldX,
                     // FuelManager fuelManager,
                     FuelTank fuelTank)
    {
        this.dragPositionProviderLeft = dragPositionProviderLeft;
        this.dragPositionProviderRight = dragPositionProviderRight;

        // this.fuelManager = fuelManager;
        this.fuelTank = fuelTank;

        this.totalFieldX = totalFieldX;

        if (dragPositionProviderLeft is IDragEventSender dragEventSenderLeft)
        {
            dragEventSenderLeft.onPositionChanged += OnDrag;
        }
        if (dragPositionProviderRight is IDragEventSender dragEventSenderRight)
        {
            dragEventSenderRight.onPositionChanged += OnDrag;
        }

        image.color = fuelTank.fuelTypeSO.value.color;

        UpdateImagePosition();
        UpdateImageSize();

        fuelTank.onFuelAmountChanged += OnFuelLevelChanged;
    }


    private void OnDestroy()
    {
        fuelTank.onFuelAmountChanged -= OnFuelLevelChanged;
    }


    private void OnFuelLevelChanged(object sender, FuelTank arg)
    {
        UpdateImageSize();
    }


    private void OnDrag(object sender, EventArgs args)
    {
        UpdateImagePosition();
        UpdateImageSize();
    }


    private void UpdateImagePosition()
    {
        float xPosition = (dragPositionProviderLeft.RightBound + dragPositionProviderRight.LeftBound) * 0.5f;
        image.rectTransform.localPosition = new Vector3(xPosition,
                                                        image.rectTransform.anchoredPosition.y,
                                                        0f);
    }
    private void UpdateImageSize()
    {
        float xSize = fuelTank.FillAmount * totalFieldX;
        image.rectTransform.sizeDelta = new Vector2(xSize, image.rectTransform.sizeDelta.y);
    }
}
