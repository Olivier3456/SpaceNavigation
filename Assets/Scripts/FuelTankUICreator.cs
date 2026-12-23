using System;
using UnityEngine;

public class FuelTankUICreator : MonoBehaviour
{
    [SerializeField] private RectTransform fuelImagePrefab;
    [SerializeField] private Transform parentUiObject;
    [SerializeField] private RectTransform backgroundImageRectTransform;
    [SerializeField] private FuelManager fuelManager;
    [SerializeField] private DraggableCreator draggableCreator;
    [SerializeField] private BasePositionProvider positionProviderLeft;
    [SerializeField] private BasePositionProvider positionProviderRight;

    private BasePositionProvider[] basePositionProviders;


    private void Awake()
    {
        draggableCreator.onDraggablesCreated += OnDraggablesCreated;
    }



    private void OnDraggablesCreated(object sender, EventArgs e)
    {
        draggableCreator.onDraggablesCreated -= OnDraggablesCreated;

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

        float totalSizeX = Mathf.Abs(positionProviderLeft.XPosition + (positionProviderLeft.XSize * 0.5f) -
                                    (positionProviderRight.XPosition - (positionProviderRight.XSize * 0.5f)));
        Debug.Log("Total field X: " + totalSizeX);

        backgroundImageRectTransform.sizeDelta = new Vector2(totalSizeX,
                                                             backgroundImageRectTransform.sizeDelta.y);

        int instantiatedCount = 0;
        for (int i = 0; i < basePositionProviders.Length - 1; i++)
        {
            RectTransform instantiatedRectTransform = Instantiate(fuelImagePrefab, backgroundImageRectTransform);
            instantiatedRectTransform.gameObject.name = $"Fuel tank image {i + 1}";

            FuelTankUI gapImage = instantiatedRectTransform.GetComponent<FuelTankUI>();


            gapImage.Init(basePositionProviders[i],
                          basePositionProviders[i + 1],
                          totalSizeX,
                          fuelManager,
                          fuelManager.FuelTanks[i]);

            instantiatedCount++;
        }

        Debug.Log($"Instantiated {instantiatedCount} gap images.");
    }
}
