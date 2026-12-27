using UnityEngine;

public class TestUpdateFuelAmount : MonoBehaviour
{
    [SerializeField] private float updateRate;
    [SerializeField] private FuelManager fuelManager;
    [SerializeField] private FuelType.Type fuelType;


    void Update()
    {
        fuelManager.AddFuelAmount(fuelType, updateRate * Time.deltaTime);
    }
}
