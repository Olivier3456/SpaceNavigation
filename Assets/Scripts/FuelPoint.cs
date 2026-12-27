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
        ShipMovement.Instance.MoveTo(transform.position, OnMovementDone);
    }


    public void OnMovementDone()
    {
        Debug.Log("Movement done!");
        wasShipHereOnce = true;

        
    }
}
