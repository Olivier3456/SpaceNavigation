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


    private void SetValue(float newValue)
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


    public bool TryChangeValue(ref float newValue)
    {
        float newValueAsked = Mathf.Clamp01(newValue);

        // We clamp the value to not exceed the other bound of the left and right tanks:
        newValueAsked = Mathf.Clamp(newValueAsked, fuelTankLeft.LeftBound, fuelTankRight.RightBound);

        // If needed, we now clamp the value to not exceed the bound of the fuel contained by the left and right tanks:
        float fuelBoundLeft = fuelTankLeft.IsLocked ? fuelTankLeft.FuelRightBound : float.MinValue;
        float fuelBoundRight = fuelTankRight.IsLocked ? fuelTankRight.FuelLeftBound : float.MaxValue;

        newValueAsked = Mathf.Clamp(newValueAsked, fuelBoundLeft, fuelBoundRight);

        if (newValueAsked == Value)
        {
            return false;
        }

        SetValue(newValueAsked);
        newValue = newValueAsked;
        // Debug.Log($"Tank separator new value: {fuelTankSeparator.Value}.");
        return true;
    }
}
