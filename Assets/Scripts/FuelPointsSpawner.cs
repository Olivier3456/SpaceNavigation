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
            bool spawnPositionFound = false;
            Vector3 candidateSpawnPosition = Vector3.zero;
            for (int j = 0; j < 100; j++)
            {
                candidateSpawnPosition = UnityEngine.Random.insideUnitCircle;
                float x = UnityEngine.Random.Range(0f, 1f);
                float y = Vector3.Distance(Vector3.zero, candidateSpawnPosition);
                if (y <= spawnProbabilityCurve.Evaluate(x))
                {
                    spawnPositionFound = true;
                    break;
                }
            }
            if (!spawnPositionFound)
            {
                Debug.LogWarning("Spawn distance not found for this point.");
                continue;
            }

            Vector3 spawnPosition = spawnRadius * candidateSpawnPosition;

            // Local space: points lie on the canvas plane and face the same way as the canvas.
            FuelPoint instantiatedFuelPoint = Instantiate(fuelPointPrefab, spawnParent);
            instantiatedFuelPoint.transform.SetLocalPositionAndRotation(spawnPosition, Quaternion.identity);

            float randomSpawnWeight = (float)UnityEngine.Random.Range(0f, (float)cumulativeSpawnWeights[^1]);

            for (int j = 0; j < arraysLength; j++)
            {
                if (randomSpawnWeight <= cumulativeSpawnWeights[j])
                {
                    // float fuelPointRadius = 0.025f;
                    instantiatedFuelPoint.Init(fuelPointsData[j]); //, fuelPointRadius);
                    fuelPointsData[j].instantiatedCount++;
                    break;
                }
            }
        }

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
