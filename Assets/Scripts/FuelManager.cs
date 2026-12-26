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


    public bool TryChangeFuelTankSeparatorValue(FuelTankSeparator fuelTankSeparator, ref float newValue)
    {
        float newValueAsked = Mathf.Clamp01(newValue);
        float valueDelta = newValueAsked - fuelTankSeparator.Value;
        // Debug.Log($"The desired new value of the Fuel Tank Separator is: {newValue}. Delta with the previous value is: {valueDelta}.");

        // We are asked to shrink the right side tank, and must verify if we can.
        if (newValueAsked > fuelTankSeparator.Value)
        {
            if (newValueAsked >= fuelTankSeparator.fuelTankRight.RightBound)
            {
                Debug.Log($"newValueAsked ({newValueAsked}) >= fuelTankSeparator.fuelTankRight.RightBound ({fuelTankSeparator.fuelTankRight.RightBound}).");
                // The value would be equal or higher than the value of the next tank separator. We don't allow that for now.
                return false;
            }

            if (fuelTankSeparator.fuelTankRight.IsLocked)
            {
                if (valueDelta >= fuelTankSeparator.fuelTankRight.EmptyAmount)
                {
                    Debug.Log($"valueDelta ({valueDelta}) >= fuelTankSeparator.fuelTankRight.EmptyAmount ({fuelTankSeparator.fuelTankRight.EmptyAmount}) and fuel tank right is locked.");
                    // We can't shrink the tank anymore.
                    return false;
                }
            }
        }
        // We are asked to shrink the left side tank, and must verify if we can.
        else if (newValueAsked < fuelTankSeparator.Value)
        {
            if (newValueAsked <= fuelTankSeparator.fuelTankLeft.LeftBound)
            {
                Debug.Log($"newValueAsked ({newValueAsked}) <= fuelTankSeparator.fuelTankLeft.LeftBound ({fuelTankSeparator.fuelTankLeft.LeftBound}).");
                // The value would be equal or lower than the value of the previous tank separator. We don't allow that for now.
                return false;
            }

            if (fuelTankSeparator.fuelTankLeft.IsLocked)
            {
                if (-valueDelta > fuelTankSeparator.fuelTankLeft.EmptyAmount)
                {
                    Debug.Log($"-valueDelta ({-valueDelta}) > fuelTankSeparator.fuelTankLeft.EmptyAmount ({fuelTankSeparator.fuelTankLeft.EmptyAmount}) and fuel tank right is locked.");
                    // We can't shrink the tank anymore.
                    return false;
                }
            }
        }
        else
        {
            Debug.Log("newValueAsked > fuelTankSeparator.Value");
            return false;
        }

        // fuelTankSeparator.Value = newValue;
        fuelTankSeparator.SetValue(newValueAsked);
        newValue = newValueAsked;
        Debug.Log($"Tank separator new value: {fuelTankSeparator.Value}.");
        return true;
    }
}
