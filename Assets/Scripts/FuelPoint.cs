using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FuelPoint : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image image;


    public FuelPointData FuelPointType { get; private set; }

    private bool wasShipHereOnce;


    public float Size { get; private set; }


    public void Init(FuelPointData fuelPointType) //, float radius)
    {
        FuelPointType = fuelPointType;

        float minSize = fuelPointType.fuelTypeSO.value.sizeMin;
        float maxSize = fuelPointType.fuelTypeSO.value.sizeMax;
        AnimationCurve sizeCurve = fuelPointType.fuelTypeSO.value.sizeRepartitionCurve;

        float candidateSize = minSize;
        for (int j = 0; j < 100; j++)
        {
            candidateSize = (float)UnityEngine.Random.Range(minSize, maxSize);
            float x = (float)UnityEngine.Random.Range(0f, 1f);
            if (candidateSize <= sizeCurve.Evaluate(x))
            {
                break;
            }
        }

        Size = candidateSize;

        image.rectTransform.sizeDelta = new(candidateSize, candidateSize);
        image.color = FuelPointType.fuelTypeSO.value.color;
    }


    public void OnPointerClick(PointerEventData eventData)
    {
        if (wasShipHereOnce)
        {
            return;
        }

        Debug.Log("Fuel point clicked: " + FuelPointType.fuelTypeSO.value.type);

        if (ShipMovement.Instance.MoveTo(transform.position, this))
        {
            ShipMovement.Instance.onMovementDone += OnMovementDone;
            Debug.Log("Will deactivate this fuel point: " + FuelPointType.fuelTypeSO.value.type);
        }
    }



    public void OnMovementDone(object sender, FuelPoint fuelPoint)
    {
        ShipMovement.Instance.onMovementDone -= OnMovementDone;

        if (fuelPoint != this)
        {
            return;
        }

        Debug.Log("Movement done!");
        wasShipHereOnce = true;
        float alpha = 0.25f;
        image.color = new Color(image.color.r,
                                image.color.g,
                                image.color.b,
                                alpha);
    }
}
