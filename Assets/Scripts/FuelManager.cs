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

        // get => maxQuantity;
        // set
        // {
        //     if (maxQuantity == value)
        //     {
        //         return;
        //     }
        //     maxQuantity = value;
        //     Debug.Log($"New fuel quantity for fuel type {fuelTypeSO.value.type}: {quantity}.");

        //     onFuelMaxQuantityChanged?.Invoke(this, this);
        // }
    }
}



public class FuelTankSeparator
{
    public FuelTank fuelTankLeft;
    public FuelTank fuelTankRight;

    /// <summary>
    /// Must be between 0 and 1.
    /// </summary>
    public float value;

    public FuelTankSeparator(FuelTank fuelTankLeft, FuelTank fuelTankRight, float value)
    {
        this.fuelTankLeft = fuelTankLeft;
        this.fuelTankRight = fuelTankRight;
        this.value = Mathf.Clamp01(value);
    }
}



public class FuelManager : MonoBehaviour
{
    [SerializeField] private FuelTank[] fuelTanks;
    public FuelTank[] FuelTanks => fuelTanks;

    public FuelTankSeparator[] FuelTypeSeparators { get; private set; }


    private void Awake()
    {
        // Fuel separators creation:
        if (fuelTanks.Length > 1)
        {
            FuelTypeSeparators = new FuelTankSeparator[fuelTanks.Length - 1];
            for (int i = 0; i < fuelTanks.Length - 1; i++)
            {
                float value = (float)i + 1 / (float)fuelTanks.Length;
                FuelTypeSeparators[i] = new FuelTankSeparator(fuelTanks[i], fuelTanks[i + 1], value);
                Debug.Log($"Created fuel separtor between fuel types {fuelTanks[i].fuelTypeSO.value} and {fuelTanks[i + 1].fuelTypeSO.value} with value: {value}.");
            }
        }

        // Fuel separators assignation to fuel tanks:
        for (int i = 0; i < fuelTanks.Length; i++)
        {
            if (i > 0)
            {
                fuelTanks[i].separatorLeft = FuelTypeSeparators[i - 1];
            }
            if (i < fuelTanks.Length - 1)
            {
                fuelTanks[i].separatorRight = FuelTypeSeparators[i];
            }
        }
    }


    public void TryChangeFuelTankSeparatorValue(FuelTankSeparator fuelTankSeparator, float newValue)
    {
        newValue = Mathf.Clamp01(newValue);
        float valueDelta = newValue - fuelTankSeparator.value;

        Debug.Log($"The desired new value of the Fuel Tank Separator is: {newValue}. Delta with the previous value is: {valueDelta}.");

        // We are asked to shrink the right side tank, and must verify if we can.
        if (valueDelta > 0f)
        {
            if (newValue >= fuelTankSeparator.fuelTankRight.LeftValue)
            {
                // The value would be equal or higher than the value of the next tank separator. We don't allow that for now.
                return;
            }
            // if (valueDelta >= fuelTankSeparator.fuelTankRight.MaxQuantity)
            // {
            //     // The value would be equal or higher than the value of the next tank separator. We don't allow that for now.
            //     return;
            // }

            if (fuelTankSeparator.fuelTankRight.IsLocked)
            {
                if (valueDelta >= fuelTankSeparator.fuelTankRight.FreeQuantity)
                {
                    // We can't shrink the tank anymore.
                    return;
                }
            }
        }
        // We are asked to shrink the left side tank, and must verify if we can.
        else if (valueDelta < 0f)
        {
            if (newValue <= fuelTankSeparator.fuelTankLeft.RightValue)
            {
                // The value would be equal or lower than the value of the previous tank separator. We don't allow that for now.
                return;
            }
            // if (-valueDelta >= fuelTankSeparator.fuelTankLeft.MaxQuantity)
            // {
            //     // The value would be equal or higher than the value of the previous tank separator. We don't allow that for now.
            //     return;
            // }

            if (fuelTankSeparator.fuelTankLeft.IsLocked)
            {
                if (-valueDelta > fuelTankSeparator.fuelTankLeft.FreeQuantity)
                {
                    // We can't shrink the tank anymore.
                    return;
                }
            }
        }
        else
        {
            return;
        }

        fuelTankSeparator.value = newValue;
        Debug.Log($"Tank separator new value: {fuelTankSeparator.value}.");
    }
}
