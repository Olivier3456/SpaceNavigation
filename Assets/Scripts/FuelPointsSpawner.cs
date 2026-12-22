using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public struct FuelPointType
{
    public enum Type { Blue, Red, Yellow, Orange, White }
    public Type type;
    public Color color;
    [Range(0f, 1f)] public float spawnWeight;


    // Debug
    [HideInInspector] public int instantiatedCount;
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
        int arraysLength = fuelPointTypes.Length;

        Debug.Log($"There are {arraysLength} different fuel point types to instantiate.");

        float[] cumulativeSpawnWeights = new float[arraysLength];

        cumulativeSpawnWeights[0] = fuelPointTypes[0].spawnWeight;

        if (arraysLength > 1)
        {
            for (int i = 1; i < arraysLength; i++)
            {
                cumulativeSpawnWeights[i] = cumulativeSpawnWeights[i - 1] + fuelPointTypes[i].spawnWeight;
            }
        }

        Debug.Log($"Cumulative spawn weights: {cumulativeSpawnWeights[^1]}.");

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 spawnPosition = UnityEngine.Random.insideUnitSphere;
            spawnPosition = new(spawnPosition.x, 0f, spawnPosition.z);

            Quaternion localRotation = Quaternion.Euler(new Vector3(90f, 0f, 0f));

            FuelPoint instantiatedFuelPoint = Instantiate(fuelPointPrefab, spawnPosition, localRotation, spawnParent);

            float randomSpawnWeight = (float)UnityEngine.Random.Range(0f, (float)cumulativeSpawnWeights[^1]);

            for (int j = 0; j < arraysLength; j++)
            {
                if (randomSpawnWeight <= cumulativeSpawnWeights[j])
                {
                    float fuelPointRadius = 0.05f;
                    instantiatedFuelPoint.Init(fuelPointTypes[j], fuelPointRadius);
                    fuelPointTypes[j].instantiatedCount++;
                    break;
                }
            }
        }

        Debug.Log($"Spawned {spawnCount} fuel points.");
        for (int i = 0; i < arraysLength; i++)
        {
            Debug.Log($"Instantiated {fuelPointTypes[i].instantiatedCount} instances of type {fuelPointTypes[i].type}.");
        }
    }
}
