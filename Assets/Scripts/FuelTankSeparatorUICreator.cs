using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class FuelTankSeparatorUICreator : MonoBehaviour
{
    [SerializeField, Required] private FuelTankSeparatorUI fuelTankSeparatorUIPrefab;
    [SerializeField, Required] private Transform instantiatedObjectsParent;
    [SerializeField, Required] private RectTransform allPositionsProvidersParent;
    [SerializeField, Required] private BasePositionProvider positionProviderLeft;
    [SerializeField, Required] private BasePositionProvider positionProviderRight;
    [SerializeField, Required] private FuelManager fuelManager;


    public event EventHandler onUISeparatorsCreated;


    private void Start()
    {
        int instantiatedUISeparatorsCount = 0;

        int uiSeparatorsCount = fuelManager.FuelTypeSeparators.Length;

        for (int i = 0; i < uiSeparatorsCount; i++)
        {
            FuelTankSeparatorUI instantiatedSeparatorUI = Instantiate(fuelTankSeparatorUIPrefab, instantiatedObjectsParent);
            instantiatedSeparatorUI.Init(fuelManager, fuelManager.FuelTypeSeparators[i]);

            instantiatedUISeparatorsCount++;
        }

        Debug.Log($"Instantiated {instantiatedUISeparatorsCount} UI Fuel Separators.");

        onUISeparatorsCreated?.Invoke(this, EventArgs.Empty);
    }
}
