using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FuelPoint : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image image;

    public float Radius { get; private set; }


    public FuelPointData FuelPointType { get; private set; }

    private bool wasShipHereOnce;


    public void Init(FuelPointData fuelPointType, float radius)
    {
        FuelPointType = fuelPointType;
        Radius = radius;

        image.rectTransform.sizeDelta = new(Radius * 2f, Radius * 2f);
        image.color = FuelPointType.fuelTypeSO.value.color;
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (wasShipHereOnce)
        {
            return;
        }

        Debug.Log("Fuel point clicked: " + FuelPointType.fuelTypeSO.value.type);
        ShipMovement.Instance.MoveTo(transform.position, this);
        ShipMovement.Instance.onMovementDone += OnMovementDone;
    }


    public void OnMovementDone(object sender, EventArgs args)
    {
        Debug.Log("Movement done!");
        wasShipHereOnce = true;
        ShipMovement.Instance.onMovementDone -= OnMovementDone;

        float alpha = 0.25f;
        image.color = new Color(image.color.r,
                                image.color.g,
                                image.color.b,
                                alpha);
    }
}
