using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GapImageHandler : MonoBehaviour
{
    [SerializeField] private RectTransform gapImagePrefab;
    [SerializeField] private Transform parentUiObject;
    [SerializeField] private Transform parentGapImages;
    [SerializeField] private Color[] imageColors;


    List<RectTransform> instantiatedRectTransforms = new();

    private BasePositionProvider[] basePositionProviders;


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

            GapImage gapImage = instantiatedRectTransform.GetComponent<GapImage>();
            gapImage.Init(basePositionProviders[i], basePositionProviders[i + 1], imageColors[i]);
        }

        Debug.Log($"Instantiated {instantiatedRectTransforms.Count} gap images.");
    }
}
