using UnityEngine;
using System;
using UnityEngine.UI;

public class FuelTankUI : MonoBehaviour
{
    [SerializeField] private Image image;


    public FuelTank FuelTank { get; private set; }


    public void Init(FuelTank fuelTank)
    {
        this.FuelTank = fuelTank;


        image.color = fuelTank.fuelTypeSO.value.color;

        UpdateImagePosition();
        UpdateImageSize();

        fuelTank.onFuelAmountChanged += OnFuelAmountChanged;
        fuelTank.onFuelMaxAmountChanged += OnFuelMaxAmountChanged;
    }


    private void OnDestroy()
    {
        FuelTank.onFuelAmountChanged -= OnFuelAmountChanged;
        FuelTank.onFuelMaxAmountChanged -= OnFuelMaxAmountChanged;
    }


    private void OnFuelAmountChanged(object sender, float newAmount)
    {
        UpdateImageSize();
    }

    private void OnFuelMaxAmountChanged(object sender, float e)
    {
        // Debug.Log($"Max Fuel amount changed (new value: {e}) for fuel tank {fuelTank.fuelTypeSO.value.type}.");
        UpdateImagePosition();
    }


    private void UpdateImagePosition()
    {
        float xPosition = GaugeUiConverter.Instance.GaugeValueToUIPosition(FuelTank.Center);

        image.rectTransform.localPosition = new Vector3(xPosition,
                                                        image.rectTransform.localPosition.y,
                                                        0f);
    }
    private void UpdateImageSize()
    {
        float xSize = FuelTank.FillAmount * GaugeUiConverter.Instance.TotalGaugeSizeX;

        image.rectTransform.sizeDelta = new Vector2(xSize, image.rectTransform.sizeDelta.y);
    }
}
