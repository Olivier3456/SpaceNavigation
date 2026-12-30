using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FuelScoopManager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField, Required] private Button button;
    [SerializeField, Required] private ShipMovement shipMovement;
    [SerializeField, Required] private FuelManager fuelManager;
    [SerializeField] private float fuelFillRate = 0.0025f;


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

        float removableFuelQuantity = GetRemovableFuelQuantity();
        if (removableFuelQuantity <= 0f)
        {
            return;
        }

        shipMovement.FuelPointStandingOn.ReduceFuelQuantity(removableFuelQuantity);
        fuelManager.AddFuelAmount(shipMovement.FuelPointStandingOn.Data.fuelTypeSO.value.type, removableFuelQuantity);
    }


    private float GetRemovableFuelQuantity()
    {
        float removableFuelQuantity = Mathf.Min(fuelFillRate, shipMovement.FuelPointStandingOn.CurrentFuelQuantity);
        if (removableFuelQuantity <= 0f)
        {
            return 0f;
        }

        float fuelEmptyAmount = fuelManager.GetFuelTankEmptyAmount(shipMovement.FuelPointStandingOn.Data.fuelTypeSO.value.type);

        removableFuelQuantity = Mathf.Min(removableFuelQuantity, fuelEmptyAmount);

        return removableFuelQuantity;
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
