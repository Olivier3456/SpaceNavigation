using System;
using Sirenix.OdinInspector;
using UnityEngine;


public class FuelManager : MonoBehaviour
{
    [SerializeField, Required] private FuelTank[] fuelTanks;
    public FuelTank[] FuelTanks => fuelTanks;

    public FuelTankSeparator[] FuelTypeSeparators { get; private set; }

    public bool HasFuel
    {
        get
        {
            for (int i = 0; i < fuelTanks.Length; i++)
            {
                if (fuelTanks[i].FillAmount <= 0f)
                {
                    return false;
                }
            }
            return true;
        }
    }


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


    public void AddFuelAmount(FuelType.Type fuelType, float valueToAdd)
    {
        valueToAdd = Mathf.Max(0f, valueToAdd);
        FuelTank target = FindFuelTankByType(fuelType);
        if (target == null) return;
        target.FillAmount += valueToAdd;
    }

    public void SubstractFuelAmount(FuelType.Type fuelType, float valueToRemove)
    {
        valueToRemove = Mathf.Max(0f, valueToRemove);
        FuelTank target = FindFuelTankByType(fuelType);
        if (target == null) return;
        target.FillAmount -= valueToRemove;
    }

    public void SetFuelAmount(FuelType.Type fuelType, float newValue)
    {
        FuelTank target = FindFuelTankByType(fuelType);
        if (target == null) return;
        target.FillAmount = newValue;
    }


    public float GetFuelTankEmptyAmount(FuelType.Type fuelType)
    {
        FuelTank fuelTank = FindFuelTankByType(fuelType);
        if (fuelTank == null)
        {
            return 0f;
        }
        return fuelTank.EmptyAmount;
    }


    private FuelTank FindFuelTankByType(FuelType.Type fuelType)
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
        // if (fuelTank == null)
        // {
        //     Debug.LogError($"Fuel Tank not found for fuel type: {fuelType}!");
        //     return null;
        // }
        return fuelTank;
    }
}
