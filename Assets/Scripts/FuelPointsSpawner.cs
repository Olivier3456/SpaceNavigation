using System;
using UnityEngine;


[Serializable]
public struct FuelPointType
{
    [Range(0, 10)] public int type;
    public Color color;
    public int spawnWeight;

    public FuelPointType(int type, Color color, int spawnWeight)
    {
        this.type = type;
        this.color = color;
        this.spawnWeight = spawnWeight;
    }
}


public class FuelPointsSpawner : MonoBehaviour
{
    [SerializeField] private FuelPoint fuelPointPrefab;
    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private int spawnCount = 1000;
    [SerializeField] private RectTransform spawnParent;
    [SerializeField] private FuelPointType[] fuelPointTypes;


    void Awake()
    {
        int totalWeight = 0;
        for (int i = 0; i < fuelPointTypes.Length; i++)
        {
            totalWeight += fuelPointTypes[i].spawnWeight;
        }
        Debug.Log("Total weight: " + totalWeight);


        float[] spawnChances = new float[fuelPointTypes.Length];
        spawnChances[0] = (float)fuelPointTypes[0].spawnWeight / (float)totalWeight;
        if (spawnChances.Length > 1)
        {
            for (int i = 1; i < fuelPointTypes.Length; i++)
            {
                spawnChances[i] = spawnChances[i - 1] + ((float)fuelPointTypes[i].spawnWeight / (float)totalWeight);
            }
        }


        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 spawnPosition = UnityEngine.Random.onUnitSphere;
            FuelPoint instantiatedFuelPoint = Instantiate(fuelPointPrefab, spawnPosition, Quaternion.identity, spawnParent);

            float randomSpawnNormalized = (float)UnityEngine.Random.Range(0f, 1f);

            for (int j = 0; j < fuelPointTypes.Length; j++)
            {
                if (randomSpawnNormalized <= spawnChances[i])
                {
                    instantiatedFuelPoint.Init(fuelPointTypes[i], spawnRadius);
                }
            }


        }
    }
}
