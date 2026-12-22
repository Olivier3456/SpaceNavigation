using UnityEngine;
using UnityEngine.UI;

public class FuelPoint : MonoBehaviour
{
    [SerializeField] private Image image;

    public float Radius { get; private set; }


    public FuelPointType FuelPointType { get; private set; }


    public void Init(FuelPointType fuelPointType, float radius)
    {
        FuelPointType = fuelPointType;
        Radius = radius;

        image.rectTransform.sizeDelta = new(Radius, Radius);
        image.color = FuelPointType.fuelTypeSO.fuelType.color;
    }
}
