using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Fuel Type SO", menuName = "Scriptable Objects/Fuel Type")]
public class FuelTypeSO : ScriptableObject
{
    public FuelType value;
}


[Serializable]
public struct FuelType
{
    public enum Type { White, Blue, Red, Yellow, Orange }
    public Type type;
    public Color color;
    public float minFuelQuantity;
    public float maxFuelQuantity;
    public AnimationCurve fuelQuantityProbabilityCurve;
}
