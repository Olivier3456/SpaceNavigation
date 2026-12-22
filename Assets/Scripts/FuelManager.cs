using System;
using UnityEngine;


[Serializable]
public struct FuelQuantity
{
    public FuelTypeSO fuelTypeSO;

    [SerializeField, Range(0f, 1f)] private float quantity;
    private float maxQuantity;


    public float Quantity
    {
        get => quantity;
        set
        {
            if (value == quantity)
            {
                return;
            }

            quantity = Mathf.Min(value, maxQuantity);
            onFuelQuantityChanged?.Invoke(this, this);
        }
    }

    public float MaxQuantity
    {
        get => maxQuantity;
        set
        {
            if (maxQuantity == value)
            {
                return;
            }
            maxQuantity = value;
            Debug.Log($"New fuel quantity for fuel type {fuelTypeSO.value.type}: {quantity}.");

            onFuelMaxQuantityChanged?.Invoke(this, this);
        }
    }

    public event EventHandler<FuelQuantity> onFuelQuantityChanged;
    public event EventHandler<FuelQuantity> onFuelMaxQuantityChanged;
}




public class FuelManager : MonoBehaviour
{
    [SerializeField] private FuelQuantity[] fuelQuantities;
    public FuelQuantity[] FuelQuantities => fuelQuantities;


    private void Awake()
    {
        // We start with the same max quantity for all fuel types.
        for (int i = 0; i < fuelQuantities.Length; i++)
        {
            fuelQuantities[i].MaxQuantity = (float)(1f / (float)fuelQuantities.Length);
            Debug.Log("Max quantity: " + fuelQuantities[i].MaxQuantity);
        }
    }


    public void TryChangeMaxQuantity(FuelType fuelType, float newValue)
    {
        for (int i = 0; i < fuelQuantities.Length; i++)
        {
            if (fuelQuantities[i].fuelTypeSO.value.type == fuelType.type)
            {
                if (fuelQuantities[i].Quantity < newValue)
                {
                    float availableQuantity = 1f;
                    for (int j = 0; j < fuelQuantities.Length; j++)
                    {
                        availableQuantity -= fuelQuantities[i].Quantity;
                    }
                    float validValue = Mathf.Min(newValue, availableQuantity);
                    fuelQuantities[i].Quantity = validValue;
                }
                else if (fuelQuantities[i].Quantity > newValue)
                {
                    fuelQuantities[i].Quantity = Mathf.Max(newValue, 0f);
                }
                break;
            }
        }
    }
}
