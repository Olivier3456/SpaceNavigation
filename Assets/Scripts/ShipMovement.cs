using System;
using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    [SerializeField] private FuelManager fuelManager;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float fuelConsumption = 1f;
    [SerializeField] private bool canGoElsewhereWhenMoving;

    public bool IsMoving => t < 1f;

    private Vector3 currentDestination;
    private Vector3 currentStartPoint;
    private float currentMoveLength;

    private float t = 1f;


    private FuelPoint fuelPointMovingTowards;
    public FuelPoint FuelPointStandingOn { get; private set; }


    public event EventHandler<FuelPoint> onMovementDone;
    public event EventHandler<FuelPoint> onMovementBegin;


    public static ShipMovement Instance { get; private set; }


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }
    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }
        Instance = null;
    }


    public bool MoveTo(Vector3 destination, FuelPoint fuelPoint)
    {
        if (IsMoving && !canGoElsewhereWhenMoving)
        {
            Debug.LogWarning("The ship is already on a trajectory. Can't set a new destination right now.");
            return false;
        }

        currentDestination = destination;
        currentStartPoint = transform.position;
        currentMoveLength = Vector3.Distance(currentStartPoint, currentDestination);
        t = 0f;
        fuelPointMovingTowards = fuelPoint;
        FuelPointStandingOn = null;
        onMovementBegin?.Invoke(this, fuelPointMovingTowards);
        return true;
    }


    private void Update()
    {
        if (!IsMoving)
        {
            // Now in FuelScoopManager.
            // if (FuelPointStandingOn != null)
            // {
            //     float fuelFillRate = 0.005f;
            //     if (FuelPointStandingOn.ReduceFuelQuantity(fuelFillRate, out float quantityReallyRemoved))
            //     {
            //         fuelManager.AddFuelAmount(FuelPointStandingOn.FuelPointType.fuelTypeSO.value.type, quantityReallyRemoved);
            //     }
            // }
            return;
        }

        if (!fuelManager.HasFuel)
        {
            Debug.Log("No fuel left in fuel tank! Can't continue the space trip.");
            fuelPointMovingTowards = null;
            t = 1f;
            return;
        }

        float increment = Time.deltaTime * speed / currentMoveLength;
        t += increment;
        t = Mathf.Clamp01(t);
        transform.position = Vector3.Lerp(currentStartPoint, currentDestination, t);

        fuelManager.SubstractFuelAmount(FuelType.Type.Blue, increment * fuelConsumption);
        fuelManager.SubstractFuelAmount(FuelType.Type.Red, increment * fuelConsumption);
        fuelManager.SubstractFuelAmount(FuelType.Type.Yellow, increment * fuelConsumption);

        if (t == 1f)
        {
            FuelPointStandingOn = fuelPointMovingTowards;
            fuelPointMovingTowards = null;
            onMovementDone?.Invoke(this, FuelPointStandingOn);
        }
    }
}
