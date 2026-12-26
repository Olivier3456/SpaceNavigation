using System;
using Sirenix.OdinInspector;
using UnityEngine;


public class FuelManager : MonoBehaviour
{
    [SerializeField, Required] private FuelTank[] fuelTanks;
    public FuelTank[] FuelTanks => fuelTanks;

    public FuelTankSeparator[] FuelTypeSeparators { get; private set; }


    private void Awake()
    {
        // Fuel separators creation:
        if (fuelTanks.Length > 1)
        {
            int fuelTypeSeparatorsCount = fuelTanks.Length - 1;
            FuelTypeSeparators = new FuelTankSeparator[fuelTypeSeparatorsCount];
            for (int i = 0; i < fuelTypeSeparatorsCount; i++)
            {
                float value = (float)((float)(i + 1) / (float)fuelTanks.Length);
                FuelTypeSeparators[i] = new FuelTankSeparator(fuelTanks[i], fuelTanks[i + 1], value);
                Debug.Log($"Created fuel separtor between fuel types {fuelTanks[i].fuelTypeSO.value.type} and {fuelTanks[i + 1].fuelTypeSO.value.type} with value: {value}.");
            }
        }

        // Fuel separators assignation to fuel tanks:
        for (int i = 0; i < fuelTanks.Length; i++)
        {
            if (i > 0)
            {
                fuelTanks[i].SetSeparatorLeft(FuelTypeSeparators[i - 1]);
            }
            if (i < fuelTanks.Length - 1)
            {
                fuelTanks[i].SetSeparatorRight(FuelTypeSeparators[i]);
            }
        }
    }


    public void TryChangeFuelTankSeparatorValue(FuelTankSeparator fuelTankSeparator, float newValue)
    {
        newValue = Mathf.Clamp01(newValue);
        float valueDelta = newValue - fuelTankSeparator.Value;
        Debug.Log($"The desired new value of the Fuel Tank Separator is: {newValue}. Delta with the previous value is: {valueDelta}.");

        // We are asked to shrink the right side tank, and must verify if we can.
        if (newValue > fuelTankSeparator.Value)
        {
            if (newValue >= fuelTankSeparator.fuelTankRight.LeftBound)
            {
                // The value would be equal or higher than the value of the next tank separator. We don't allow that for now.
                return;
            }

            if (fuelTankSeparator.fuelTankRight.IsLocked)
            {
                if (valueDelta >= fuelTankSeparator.fuelTankRight.EmptyAmount)
                {
                    // We can't shrink the tank anymore.
                    return;
                }
            }
        }
        // We are asked to shrink the left side tank, and must verify if we can.
        else if (newValue < fuelTankSeparator.Value)
        {
            if (newValue <= fuelTankSeparator.fuelTankLeft.RightBound)
            {
                // The value would be equal or lower than the value of the previous tank separator. We don't allow that for now.
                return;
            }

            if (fuelTankSeparator.fuelTankLeft.IsLocked)
            {
                if (-valueDelta > fuelTankSeparator.fuelTankLeft.EmptyAmount)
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

        // fuelTankSeparator.Value = newValue;
        fuelTankSeparator.SetValue(newValue);
        Debug.Log($"Tank separator new value: {fuelTankSeparator.Value}.");
    }
}
