using UnityEngine;

public class GapImageHandler : MonoBehaviour
{
    [SerializeField] private RectTransform gapImagePrefab;
    [SerializeField] private Transform parentUiObject;
    [SerializeField] private Transform parentGapImages;
    [SerializeField] private Color[] imageColors;

    [SerializeField] private bool limitDrag = true;


    private BasePositionProvider[] basePositionProviders;


    public static bool LimitDrag { get; private set; }
    public static void SetLimitDrag(bool enableLimitDrag)
    {
        LimitDrag = enableLimitDrag;
    }


    private void Awake()
    {
        SetLimitDrag(limitDrag);

        basePositionProviders = parentUiObject.GetComponentsInChildren<BasePositionProvider>();

        Debug.Log($"Found {basePositionProviders.Length} BasePositionProviders.");

        CreateGapImages();
    }


#if UNITY_EDITOR
    private void Update()
    {
        SetLimitDrag(limitDrag);
    }
#endif


    private void CreateGapImages()
    {
        if (basePositionProviders == null || basePositionProviders.Length < 2)
        {
            return;
        }

        int instantiatedCount = 0;
        for (int i = 0; i < basePositionProviders.Length - 1; i++)
        {
            RectTransform instantiatedRectTransform = Instantiate(gapImagePrefab, parentGapImages);
            instantiatedRectTransform.gameObject.name = $"Gap Image {i + 1}";

            GapImage gapImage = instantiatedRectTransform.GetComponent<GapImage>();
            gapImage.Init(basePositionProviders[i], basePositionProviders[i + 1], imageColors[i]);

            instantiatedCount++;
        }

        Debug.Log($"Instantiated {instantiatedCount} gap images.");
    }
}
