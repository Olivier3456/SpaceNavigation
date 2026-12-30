using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FuelScoopManager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Button button;
    [SerializeField] private ShipMovement shipMovement;
    [SerializeField] private FuelManager fuelManager;


    private bool isButtonClicked;


    void Update()
    {
        button.interactable = !shipMovement.IsMoving && shipMovement.FuelPointStandingOn != null;

        if (!isButtonClicked)
        {
            return;
        }
        if (shipMovement.IsMoving)
        {
            return;
        }

        if (shipMovement.FuelPointStandingOn == null)
        {
            return;
        }

        float fuelFillRate = 0.0025f;
        float fuelQuantityToRemoveThisFrame = Mathf.Min(fuelFillRate, shipMovement.FuelPointStandingOn.CurrentFuelQuantity);
        if (fuelQuantityToRemoveThisFrame <= 0f)
        {
            return;
        }

        float fuelEmptyAmount = fuelManager.GetFuelTankEmptyAmount(shipMovement.FuelPointStandingOn.Data.fuelTypeSO.value.type);

        fuelQuantityToRemoveThisFrame = Mathf.Min(fuelQuantityToRemoveThisFrame, fuelEmptyAmount);

        if (fuelQuantityToRemoveThisFrame <= 0f)
        {
            return;
        }

        //The tests are now made earlier, so we can simplie the following functions.
        if (shipMovement.FuelPointStandingOn.TryReduceFuelQuantity(fuelQuantityToRemoveThisFrame, out float quantityReallyRemoved))
        {
            fuelManager.AddFuelAmount(shipMovement.FuelPointStandingOn.Data.fuelTypeSO.value.type, quantityReallyRemoved);
        }



        // if (shipMovement.FuelPointStandingOn.TryReduceFuelQuantity(fuelFillRate, out float quantityReallyRemoved))
        // {
        //     fuelManager.AddFuelAmount(shipMovement.FuelPointStandingOn.Data.fuelTypeSO.value.type, quantityReallyRemoved);
        // }
    }


    public void OnPointerDown(PointerEventData eventData)
    {
        isButtonClicked = true;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        isButtonClicked = false;
    }
}
