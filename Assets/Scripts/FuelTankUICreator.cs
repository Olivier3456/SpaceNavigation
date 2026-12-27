using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class FuelTankUICreator : MonoBehaviour
{
    [SerializeField, Required] private RectTransform fuelImagePrefab;
    [SerializeField, Required] private Transform parentUiObject;
    [SerializeField, Required] private RectTransform backgroundImageRectTransform;
    [SerializeField, Required] private FuelManager fuelManager;
    [SerializeField, Required] private FuelTankSeparatorUICreator fuelTankSeparatorUiCreator;
    [SerializeField, Required] private BasePositionProvider positionProviderLeft;
    [SerializeField, Required] private BasePositionProvider positionProviderRight;


    private void Awake()
    {
        fuelTankSeparatorUiCreator.onUISeparatorsCreated += OnUISeparatorsCreated;
    }


    private void OnUISeparatorsCreated(object sender, EventArgs e)
    {
        fuelTankSeparatorUiCreator.onUISeparatorsCreated -= OnUISeparatorsCreated;
        CreateFuelTankUI();
    }

    private void CreateFuelTankUI()
    {
        // Background image.
        float totalSizeX = Mathf.Abs(positionProviderLeft.RightBound - positionProviderRight.LeftBound);
        Debug.Log("Total size X for usable fuel gauge: " + totalSizeX);

        backgroundImageRectTransform.sizeDelta = new Vector2(totalSizeX,
                                                             backgroundImageRectTransform.sizeDelta.y);


        // Fuel images.
        int instantiatedCount = 0;
        int fuelTanksToInstantiate = fuelManager.FuelTanks.Length;
        Debug.Log($"Instantiating {fuelTanksToInstantiate} fuel tank images...");
        for (int i = 0; i < fuelManager.FuelTanks.Length; i++)
        {
            RectTransform instantiatedRectTransform = Instantiate(fuelImagePrefab, backgroundImageRectTransform);
            instantiatedRectTransform.gameObject.name = $"Fuel tank image {i + 1}";

            FuelTankUI fuelTankUI = instantiatedRectTransform.GetComponent<FuelTankUI>();


            fuelTankUI.Init(fuelManager.FuelTanks[i]);

            instantiatedCount++;
        }

        Debug.Log($"Instantiated {instantiatedCount} fuel images.");
    }
}
