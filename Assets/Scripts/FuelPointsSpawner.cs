using System;
using UnityEngine;

[Serializable]
public struct FuelPointData
{
    [Range(0f, 1f)] public float spawnWeight;
    public FuelTypeSO fuelTypeSO;

    // Debug
    [HideInInspector] public int instantiatedCount;
}


public class FuelPointsSpawner : MonoBehaviour
{
    [SerializeField] private FuelPoint fuelPointPrefab;
    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private int spawnCount = 1000;
    [SerializeField] private RectTransform spawnParent;
    [SerializeField] private FuelPointData[] fuelPointsData;
    [SerializeField] private AnimationCurve spawnProbabilityCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    [Header("Debug")]
    [SerializeField] private bool log;


    void Awake()
    {
        int arraysLength = fuelPointsData.Length;

        if (log) Debug.Log($"There are {arraysLength} different fuel point types to instantiate.");

        float[] cumulativeSpawnWeights = new float[arraysLength];

        cumulativeSpawnWeights[0] = fuelPointsData[0].spawnWeight;

        if (arraysLength > 1)
        {
            for (int i = 1; i < arraysLength; i++)
            {
                cumulativeSpawnWeights[i] = cumulativeSpawnWeights[i - 1] + fuelPointsData[i].spawnWeight;
            }
        }

        if (log) Debug.Log($"Cumulative spawn weights: {cumulativeSpawnWeights[^1]}.");


        for (int i = 0; i < spawnCount; i++)
        {
            float distanceOnRadius = 0f;
            bool distanceFound = false;
            for (int j = 0; j < 100; j++)
            {
                float x = UnityEngine.Random.Range(0f, 1f);
                float y = UnityEngine.Random.Range(0f, 1f);
                if (y <= spawnProbabilityCurve.Evaluate(x))
                {
                    distanceOnRadius = x;
                    distanceFound = true;
                    break;
                }
            }
            if (!distanceFound)
            {
                Debug.LogWarning("Spawn distance not found for this point.");
                continue;
            }

            Vector3 spawnPosition = spawnRadius * distanceOnRadius * UnityEngine.Random.onUnitCircle;
            // spawnPosition = new(spawnPosition.x, 0f, spawnPosition.z);

            Quaternion localRotation = Quaternion.Euler(new Vector3(0f, 0f, 90f));

            FuelPoint instantiatedFuelPoint = Instantiate(fuelPointPrefab, spawnPosition, localRotation, spawnParent);

            float randomSpawnWeight = (float)UnityEngine.Random.Range(0f, (float)cumulativeSpawnWeights[^1]);

            for (int j = 0; j < arraysLength; j++)
            {
                if (randomSpawnWeight <= cumulativeSpawnWeights[j])
                {
                    float fuelPointRadius = 0.05f;
                    instantiatedFuelPoint.Init(fuelPointsData[j], fuelPointRadius);
                    fuelPointsData[j].instantiatedCount++;
                    break;
                }
            }
        }

        spawnParent.transform.LookAt(Vector3.right);

        if (log)
        {
            Debug.Log($"Spawned {spawnCount} fuel points.");
            for (int i = 0; i < arraysLength; i++)
            {
                Debug.Log($"Instantiated {fuelPointsData[i].instantiatedCount} instances of type {fuelPointsData[i].fuelTypeSO.value.type}.");
            }
        }
    }
}
