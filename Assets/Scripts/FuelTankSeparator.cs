using UnityEngine;


public class FuelTankSeparator
{
    public FuelTank fuelTankLeft;
    public FuelTank fuelTankRight;

    /// <summary>
    /// Must always be between 0 and 1.
    /// </summary>
    public float value;

    public FuelTankSeparator(FuelTank fuelTankLeft, FuelTank fuelTankRight, float value)
    {
        this.fuelTankLeft = fuelTankLeft;
        this.fuelTankRight = fuelTankRight;
        this.value = Mathf.Clamp01(value);
    }
}
