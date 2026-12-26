using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class FuelImagesCreator : MonoBehaviour
{
    [SerializeField, Required] private RectTransform fuelImagePrefab;
    [SerializeField, Required] private Transform parentUiObject;
    [SerializeField, Required] private RectTransform backgroundImageRectTransform;
    [SerializeField, Required] private FuelManager fuelManager;
    [SerializeField, Required] private FuelTankSeparatorUICreator fuelTankSeparatorUiCreator;
    [SerializeField, Required] private BasePositionProvider positionProviderLeft;
    [SerializeField, Required] private BasePositionProvider positionProviderRight;

    private BasePositionProvider[] basePositionProviders;


    private void Awake()
    {
        fuelTankSeparatorUiCreator.onUISeparatorsCreated += OnUISeparatorsCreated;
    }


    private void OnUISeparatorsCreated(object sender, EventArgs e)
    {
        fuelTankSeparatorUiCreator.onUISeparatorsCreated -= OnUISeparatorsCreated;

        basePositionProviders = parentUiObject.GetComponentsInChildren<BasePositionProvider>();

        Debug.Log($"Found {basePositionProviders.Length} BasePositionProviders.");

        CreateFuelTankUI();
    }

    private void CreateFuelTankUI()
    {
        if (basePositionProviders == null || basePositionProviders.Length < 2)
        {
            return;
        }

        // Background image.
        float totalSizeX = Mathf.Abs(positionProviderLeft.RightBound - positionProviderRight.LeftBound);
        Debug.Log("Total size X for fuel tanks: " + totalSizeX);

        backgroundImageRectTransform.sizeDelta = new Vector2(totalSizeX,
                                                             backgroundImageRectTransform.sizeDelta.y);


        // Fuel images.
        int instantiatedCount = 0;
        for (int i = 0; i < basePositionProviders.Length - 1; i++)
        {
            RectTransform instantiatedRectTransform = Instantiate(fuelImagePrefab, backgroundImageRectTransform);
            instantiatedRectTransform.gameObject.name = $"Fuel tank image {i + 1}";

            FuelImage fuelTankUI = instantiatedRectTransform.GetComponent<FuelImage>();


            fuelTankUI.Init(positionProviderLeft,
                            positionProviderRight,
                            // totalSizeX,
                            // fuelManager,
                            fuelManager.FuelTanks[i]);

            instantiatedCount++;
        }

        Debug.Log($"Instantiated {instantiatedCount} fuel images.");
    }
}
