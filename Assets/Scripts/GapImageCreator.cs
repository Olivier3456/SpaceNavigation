using System;
using UnityEngine;

public class GapImageCreator : MonoBehaviour
{
    [SerializeField] private RectTransform gapImagePrefab;
    [SerializeField] private Transform parentUiObject;
    [SerializeField] private Transform parentGapImages;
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

        CreateGapImages();
    }

    private void CreateGapImages()
    {
        if (basePositionProviders == null || basePositionProviders.Length < 2)
        {
            return;
        }

        float totalFieldX = Mathf.Abs(positionProviderLeft.XPosition + (positionProviderLeft.XSize * 0.5f) -
                                      (positionProviderRight.XPosition - (positionProviderRight.XSize * 0.5f)));
        Debug.Log("Total field X: " + totalFieldX);

        int instantiatedCount = 0;
        for (int i = 0; i < basePositionProviders.Length - 1; i++)
        {
            RectTransform instantiatedRectTransform = Instantiate(gapImagePrefab, parentGapImages);
            instantiatedRectTransform.gameObject.name = $"Gap Image {i + 1}";

            GapImage gapImage = instantiatedRectTransform.GetComponent<GapImage>();


            gapImage.Init(basePositionProviders[i],
                          basePositionProviders[i + 1],
                          totalFieldX,
                          fuelManager,
                          fuelManager.FuelQuantities[i]);

            instantiatedCount++;
        }

        Debug.Log($"Instantiated {instantiatedCount} gap images.");
    }
}
