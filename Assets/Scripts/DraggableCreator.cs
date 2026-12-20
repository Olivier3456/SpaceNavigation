using System;
using UnityEngine;

public class DraggableCreator : MonoBehaviour
{
    [SerializeField] private Draggable draggablePrefab;
    [SerializeField] private Transform graggablesParent;
    [SerializeField] private RectTransform allPositionsProvidersParent;
    [SerializeField] private BasePositionProvider positionProviderLeft;
    [SerializeField] private BasePositionProvider positionProviderRight;
    [SerializeField, Range(0, 1f)] private float[] draggablesNormalizedPosition;


    public event EventHandler onDraggablesCreated;


    private void Start()
    {
        int instantiatedGrabbablesCount = 0;
        for (int i = 0; i < draggablesNormalizedPosition.Length; i++)
        {
            Draggable instantiatedGrabbable = Instantiate(draggablePrefab, graggablesParent);
            instantiatedGrabbable.Init(allPositionsProvidersParent);

            float leftBound = positionProviderLeft.XPosition + (positionProviderLeft.XSize * 0.5f);
            float rightBound = positionProviderRight.XPosition - (positionProviderRight.XSize * 0.5f);
            float xPosition = Mathf.Lerp(leftBound, rightBound, draggablesNormalizedPosition[i]);

            RectTransform instantiatedRectTransform = instantiatedGrabbable.GetComponent<RectTransform>();
            instantiatedRectTransform.localPosition = new(xPosition, positionProviderLeft.YPosition);

            instantiatedGrabbablesCount++;
        }

        Debug.Log($"Created {instantiatedGrabbablesCount} draggables.");

        onDraggablesCreated?.Invoke(this, EventArgs.Empty);
    }
}
