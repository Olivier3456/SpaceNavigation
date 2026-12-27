using System;
using UnityEngine;

public class ShipMovement : MonoBehaviour
{
    [SerializeField] private FuelManager fuelManager;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float fuelConsumption = 1f;


    public bool IsMoving => t < 1f;

    private Vector3 currentDestination;
    private Vector3 currentStartPoint;
    private float currentMoveLength;

    private Action onMovementDone;

    private float t = 1f;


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



    public void MoveTo(Vector3 destination, Action onMovementDone)
    {
        if (IsMoving)
        {
            Debug.LogWarning("The ship is already moving. Can't move elswhere");
            return;
        }

        currentDestination = destination;
        currentStartPoint = transform.position;
        currentMoveLength = Vector3.Distance(currentStartPoint, currentDestination);
        t = 0f;
        this.onMovementDone = onMovementDone;
    }


    private void Update()
    {
        if (!IsMoving)
        {
            if (onMovementDone != null)
            {
                onMovementDone.Invoke();
                onMovementDone = null;
            }
            return;
        }

        if (!fuelManager.HasFuel)
        {
            Debug.Log("No fuel left in fuel tank! Can't continue the space trip.");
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
    }
}
