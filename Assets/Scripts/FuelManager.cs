using System;
using UnityEngine;


[Serializable]
public struct FuelQuantity
{
    public FuelTypeSO fuelTypeSO;

    [SerializeField, Range(0f, 1f)] private float quantity;
    public float Quantity
    {
        get => quantity;
        set
        {
            if (value == quantity)
            {
                return;
            }
            quantity = value;
            onFuelLevelChanged?.Invoke(this, this);
        }
    }

    public event EventHandler<FuelQuantity> onFuelLevelChanged;
}


public class FuelManager : MonoBehaviour
{
    [SerializeField] private FuelQuantity[] fuelQuantities;
    public FuelQuantity[] FuelQuantities => fuelQuantities;

    public event EventHandler<FuelQuantity> onAnyFuelLevelChanged;



    void OnEnable()
    {
        for (int i = 0; i < fuelQuantities.Length; i++)
        {
            fuelQuantities[i].onFuelLevelChanged += OnFuelLevelChanged;
        }
    }


    void OnDisable()
    {
        for (int i = 0; i < fuelQuantities.Length; i++)
        {
            fuelQuantities[i].onFuelLevelChanged -= OnFuelLevelChanged;
        }
    }


    private void OnFuelLevelChanged(object sender, FuelQuantity arg)
    {

    }



    void Start()
    {

    }
}
