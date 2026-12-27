using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FuelPoint : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image image;

    public float Radius { get; private set; }


    public FuelPointData FuelPointType { get; private set; }


    public void Init(FuelPointData fuelPointType, float radius)
    {
        FuelPointType = fuelPointType;
        Radius = radius;

        image.rectTransform.sizeDelta = new(Radius * 2f, Radius * 2f);
        image.color = FuelPointType.fuelTypeSO.value.color;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Fuel point clicked: " + FuelPointType.fuelTypeSO.value.type);
    }
}
