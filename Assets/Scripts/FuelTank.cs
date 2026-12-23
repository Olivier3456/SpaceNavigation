using System;
using UnityEngine;


[Serializable]
public class FuelTank
{
    public FuelTypeSO fuelTypeSO;
    [SerializeField, Range(0f, 1f)] private float quantity;
    // private float maxQuantity;
    [SerializeField] private bool isLocked;
    public bool IsLocked => isLocked;

    public float FreeQuantity => MaxQuantity - quantity;


    public FuelTankSeparator separatorLeft;
    public FuelTankSeparator separatorRight;

    public event EventHandler<FuelTank> onFuelQuantityChanged;
    public event EventHandler<FuelTank> onFuelMaxQuantityChanged;

    public float Quantity
    {
        get => quantity;
        set
        {
            if (value == quantity)
            {
                return;
            }

            quantity = Mathf.Min(value, MaxQuantity);
            onFuelQuantityChanged?.Invoke(this, this);
        }
    }


    public float LeftValue
    {
        get
        {
            if (separatorLeft == null)
            {
                return 0f;
            }
            else
            {
                return separatorLeft.value;
            }
        }
    }

    public float RightValue
    {
        get
        {
            if (separatorRight == null)
            {
                return 1f;
            }
            else
            {
                return separatorRight.value;
            }
        }
    }

    public float MaxQuantity
    {
        get
        {
            return RightValue - LeftValue;
        }
    }
}