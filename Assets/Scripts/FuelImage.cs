using UnityEngine;
using System;
using UnityEngine.UI;

public class FuelImage : MonoBehaviour
{
    [SerializeField] private Image image;

    private IDragPositionProvider gaugeLeftobject;
    private IDragPositionProvider gaugeRightObject;

    private FuelTank fuelTank;


    private float FuelGaugeTotalSizeX => Mathf.Abs(gaugeLeftobject.RightBound - gaugeRightObject.LeftBound);


    public void Init(IDragPositionProvider gaugeLeftobject,
                     IDragPositionProvider gaugeRightObject,
                     FuelTank fuelTank)
    {
        this.gaugeLeftobject = gaugeLeftobject;
        this.gaugeRightObject = gaugeRightObject;

        this.fuelTank = fuelTank;


        image.color = fuelTank.fuelTypeSO.value.color;

        UpdateImagePosition();
        UpdateImageSize();

        fuelTank.onFuelAmountChanged += OnFuelAmountChanged;
        fuelTank.onFuelMaxAmountChanged += OnFuelMaxAmountChanged;
    }


    private void OnDestroy()
    {
        fuelTank.onFuelAmountChanged -= OnFuelAmountChanged;
        fuelTank.onFuelMaxAmountChanged -= OnFuelMaxAmountChanged;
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
        float t = (fuelTank.RightBound + fuelTank.LeftBound) * 0.5f;

        float xPosition = Mathf.Lerp(gaugeLeftobject.RightBound, gaugeRightObject.LeftBound, t);

        image.rectTransform.localPosition = new Vector3(xPosition,
                                                        image.rectTransform.localPosition.y,
                                                        0f);
    }
    private void UpdateImageSize()
    {
        float xSize = fuelTank.FillAmount * FuelGaugeTotalSizeX;

        image.rectTransform.sizeDelta = new Vector2(xSize, image.rectTransform.sizeDelta.y);
    }
}
