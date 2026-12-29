using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FuelPoint : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image image;

    [SerializeField] private float minQuantityToExist = 0.01f;


    public FuelPointData FuelPointType { get; private set; }

    private bool wasShipHereOnce;


    public float CurrentFuelQuantity { get; private set; }


    private const float SIZE_FACTOR = 0.5f;


    public void Init(FuelPointData fuelPointType) //, float radius)
    {
        FuelPointType = fuelPointType;

        float minFuelQuantity = fuelPointType.fuelTypeSO.value.minFuelQuantity;
        float maxFuelQuantity = fuelPointType.fuelTypeSO.value.maxFuelQuantity;
        AnimationCurve fuelQuantityCurve = fuelPointType.fuelTypeSO.value.fuelQuantityProbabilityCurve;

        float candidateFuelQuantity = minFuelQuantity;
        for (int j = 0; j < 100; j++)
        {
            candidateFuelQuantity = (float)UnityEngine.Random.Range(minFuelQuantity, maxFuelQuantity);
            float x = (float)UnityEngine.Random.Range(0f, 1f);
            if (candidateFuelQuantity <= fuelQuantityCurve.Evaluate(x))
            {
                break;
            }
        }

        CurrentFuelQuantity = candidateFuelQuantity;

        UpdateSize();

        image.color = FuelPointType.fuelTypeSO.value.color;
    }



    private void UpdateSize()
    {
        image.rectTransform.sizeDelta = new(CurrentFuelQuantity * SIZE_FACTOR,
                                           CurrentFuelQuantity * SIZE_FACTOR);
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (wasShipHereOnce)
        {
            return;
        }

        Debug.Log("Fuel point clicked: " + FuelPointType.fuelTypeSO.value.type);

        if (ShipMovement.Instance.MoveTo(transform.position, this))
        {
            ShipMovement.Instance.onMovementDone += OnMovementDone;
            Debug.Log("Will deactivate this fuel point: " + FuelPointType.fuelTypeSO.value.type);
        }
    }


    public bool ReduceFuelQuantity(float quantityToRemove, out float quantityReallyRemoved)
    {
        if (CurrentFuelQuantity <= 0f)
        {
            quantityReallyRemoved = 0f;
            return false;
        }
        float previousQuantity = CurrentFuelQuantity;

        quantityToRemove = Mathf.Max(0f, quantityToRemove);

        CurrentFuelQuantity -= quantityToRemove;
        CurrentFuelQuantity = Mathf.Max(0f, CurrentFuelQuantity);

        quantityReallyRemoved = previousQuantity - CurrentFuelQuantity;

        UpdateSize();

        return true;
    }




    public void OnMovementDone(object sender, FuelPoint fuelPoint)
    {
        ShipMovement.Instance.onMovementDone -= OnMovementDone;

        if (fuelPoint != this)
        {
            return;
        }

        Debug.Log("Movement done!");
        wasShipHereOnce = true;
        float alpha = 0.25f;
        image.color = new Color(image.color.r,
                                image.color.g,
                                image.color.b,
                                alpha);
    }
}
