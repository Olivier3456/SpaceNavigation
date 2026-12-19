using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GapImageHandler : MonoBehaviour
{
    [SerializeField] private RectTransform gapImagePrefab;
    [SerializeField] private Transform parentUiObject;
    [SerializeField] private Transform parentGapImages;
    [SerializeField] private BasePositionProvider[] basePositionProviders;
    [SerializeField] private Color[] imageColors;


    List<RectTransform> instantiatedRectTransforms = new();


    private void Start()
    {
        basePositionProviders = parentUiObject.GetComponentsInChildren<BasePositionProvider>();

        Debug.Log($"Found {basePositionProviders.Length} BasePositionProviders.");

        CreateGapImages();
    }


    private void CreateGapImages()
    {
        if (basePositionProviders == null || basePositionProviders.Length < 2)
        {
            return;
        }

        for (int i = 0; i < basePositionProviders.Length - 1; i++)
        {
            RectTransform instantiatedRectTransform = Instantiate(gapImagePrefab, parentGapImages);
            instantiatedRectTransform.gameObject.name = $"Gap Image {i + 1}";

            instantiatedRectTransform.GetComponent<Image>().color = imageColors[i];

            float middlePoint = (basePositionProviders[i + 1].XPosition + basePositionProviders[i].XPosition) * 0.5f;
            instantiatedRectTransform.localPosition = new Vector3(middlePoint, basePositionProviders[i].YPosition, 0f);

            float distance = Mathf.Abs(basePositionProviders[i + 1].XPosition - basePositionProviders[i].XPosition);
            instantiatedRectTransform.sizeDelta = new Vector2(distance, instantiatedRectTransform.sizeDelta.y);

            instantiatedRectTransforms.Add(instantiatedRectTransform);

            Debug.Log($"[{instantiatedRectTransform.gameObject.name}] -- Instantiated image bound objects: {basePositionProviders[i].gameObject.name}, {basePositionProviders[i + 1].gameObject.name}");
        }

        Debug.Log($"Instantiated {instantiatedRectTransforms.Count} gap images.");
    }
}
