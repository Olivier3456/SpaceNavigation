using System;
using UnityEngine;


public class FuelTankSeparator
{
    public FuelTank fuelTankLeft;
    public FuelTank fuelTankRight;


    public event EventHandler<float> onValueChanged;


    /// <summary>
    /// Must always be between 0 and 1.
    /// </summary>
    public float Value
    {
        get; private set;
    }


    public void SetValue(float newValue)
    {
        float clampedNewValue = Mathf.Clamp01(newValue);
        if (clampedNewValue == Value)
        {
            return;
        }
        Value = clampedNewValue;
        onValueChanged?.Invoke(this, Value);
    }


    public FuelTankSeparator(FuelTank fuelTankLeft, FuelTank fuelTankRight, float value)
    {
        this.fuelTankLeft = fuelTankLeft;
        this.fuelTankRight = fuelTankRight;
        this.Value = Mathf.Clamp01(value);
    }
}
