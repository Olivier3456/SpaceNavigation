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
        int instantiatedGrabbablesCount = 0;

        int draggablesCount = fuelManager.FuelTanks.Length - 1;

        for (int i = 0; i < draggablesCount; i++)
        {
            FuelTankSeparatorUI instantiatedSeparatorUI = Instantiate(fuelTankSeparatorUIPrefab, instantiatedObjectsParent);
            instantiatedSeparatorUI.Init(allPositionsProvidersParent);

            float leftBound = positionProviderLeft.RightBound;
            float rightBound = positionProviderRight.LeftBound;
            float t = (float)((float)(i + 1) / (float)(draggablesCount + 1));
            float xPosition = Mathf.Lerp(leftBound, rightBound, t);

            Debug.Log($"t({i}) = " + t);

            RectTransform instantiatedRectTransform = instantiatedSeparatorUI.GetComponent<RectTransform>();
            instantiatedRectTransform.localPosition = new(xPosition, positionProviderLeft.YPosition);

            instantiatedGrabbablesCount++;
        }

        Debug.Log($"Created {instantiatedGrabbablesCount} draggables.");

        onUISeparatorsCreated?.Invoke(this, EventArgs.Empty);
    }
}
