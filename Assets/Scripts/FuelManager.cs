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

        // We clamp the value to not exceed the other bound of the left and right tanks:
        newValueAsked = Mathf.Clamp(newValueAsked, fuelTankSeparator.fuelTankLeft.LeftBound, fuelTankSeparator.fuelTankRight.RightBound);

        // If needed, we now clamp the value to not exceed the bound of the fuel contained by the left and right tanks:
        float fuelBoundLeft = fuelTankSeparator.fuelTankLeft.IsLocked ? fuelTankSeparator.fuelTankLeft.FuelRightBound : float.MinValue;
        float fuelBoundRight = fuelTankSeparator.fuelTankRight.IsLocked ? fuelTankSeparator.fuelTankRight.FuelLeftBound : float.MaxValue;

        newValueAsked = Mathf.Clamp(newValueAsked, fuelBoundLeft, fuelBoundRight);

        if (newValueAsked == fuelTankSeparator.Value)
        {
            return false;
        }

        fuelTankSeparator.SetValue(newValueAsked);
        newValue = newValueAsked;
        // Debug.Log($"Tank separator new value: {fuelTankSeparator.Value}.");
        return true;
    }


    public void AddFuelAmount(FuelType.Type fuelType, float valueToAdd)
    {
        FuelTank fuelTank = null;
        for (int i = 0; i < fuelTanks.Length; i++)
        {
            if (fuelTanks[i].fuelTypeSO.value.type == fuelType)
            {
                fuelTank = fuelTanks[i];
                break;
            }
        }
        if (fuelTank == null)
        {
            Debug.LogError($"Fuel Tank not found for fuel type: {fuelType}! Cant update fuel amount.");
            return;
        }
        fuelTank.FillAmount += valueToAdd;
    }
}
