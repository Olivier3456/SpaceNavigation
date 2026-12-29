using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FuelPoint : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image image;

    [SerializeField] private float minQuantityToBeActive = 0.01f;


    public FuelPointData FuelPointType { get; private set; }


    public bool IsFuelPointActive { get; private set; } = true;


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
        if (!IsFuelPointActive)
        {
            return;
        }

        Debug.Log("Fuel point clicked: " + FuelPointType.fuelTypeSO.value.type);

        if (ShipMovement.Instance.MoveTo(transform.position, this))
        {
            ShipMovement.Instance.onMovementBegin += OnShipMovementBegin;
            // Debug.Log("Will deactivate this fuel point: " + FuelPointType.fuelTypeSO.value.type);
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
        TryDeactivateFuelPoint(0f); // The ship is scooping fuel: only disable the fuel point if its totally empty.

        return true;
    }


    private void TryDeactivateFuelPoint(float minThreshold)
    {
        if (CurrentFuelQuantity > minThreshold)
        {
            return;
        }

        image.gameObject.SetActive(false);
        IsFuelPointActive = false;
    }


    private void OnShipMovementBegin(object sender, FuelPoint fuelPoint)
    {
        if (fuelPoint == this)
        {
            Debug.LogError("This should not happen!");
            return;
        }

        ShipMovement.Instance.onMovementBegin -= OnShipMovementBegin;
        TryDeactivateFuelPoint(minQuantityToBeActive);
    }
}
