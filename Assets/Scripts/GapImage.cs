using UnityEngine;
using System;
using UnityEngine.UI;

public class GapImage : MonoBehaviour, IDragLimiter
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image fillImage;
    // [SerializeField, Range(0f, 1f)] private float fillAmount = 0.5f;

    [SerializeField] private bool limitDrag = true;

    private IDragPositionProvider dragPositionProviderLeft;
    private IDragPositionProvider dragPositionProviderRight;

    private FuelManager fuelManager;
    private FuelQuantity fuelQuantity;


    private float totalFieldX;


    public bool LimitDrag
    {
        get => limitDrag;
        set => limitDrag = value;
    }


    // public float FillAmount
    // {
    //     get => fillAmount;
    //     set
    //     {
    //         fillAmount = value;
    //         InitFillImagePositionAndSize();
    //     }
    // }


    public void Init(IDragPositionProvider dragPositionProviderLeft,
                     IDragPositionProvider dragPositionProviderRight,
                     float totalFieldX,
                     FuelManager fuelManager,
                     FuelQuantity fuelQuantity)
    {
        this.dragPositionProviderLeft = dragPositionProviderLeft;
        this.dragPositionProviderRight = dragPositionProviderRight;

        this.fuelManager = fuelManager;
        this.fuelQuantity = fuelQuantity;

        this.totalFieldX = totalFieldX;

        if (dragPositionProviderLeft is IDragEventSender dragEventSenderLeft)
        {
            dragEventSenderLeft.onPositionChanged += OnDrag;
        }
        if (dragPositionProviderRight is IDragEventSender dragEventSenderRight)
        {
            dragEventSenderRight.onPositionChanged += OnDrag;
        }

        if (dragPositionProviderLeft is IDragLimitable dragLimitableLeft)
        {
            dragLimitableLeft.AddDragLimiter(this);
        }
        if (dragPositionProviderRight is IDragLimitable dragLimitableRight)
        {
            dragLimitableRight.AddDragLimiter(this);
        }

        fillImage.color = fuelQuantity.fuelTypeSO.value.color;

        SetBackgroundImagePositionAndSize();
        InitFillImagePositionAndSize();

        fuelQuantity.onFuelLevelChanged += OnFuelLevelChanged;
    }


    private void OnDestroy()
    {
        Unregister(dragPositionProviderLeft);
        Unregister(dragPositionProviderRight);

        fuelQuantity.onFuelLevelChanged -= OnFuelLevelChanged;
    }


    private void OnFuelLevelChanged(object sender, FuelQuantity arg)
    {
        UpdateFillImagePositionAndSize();
    }


    private void Unregister(IDragPositionProvider dragPositionProvider)
    {
        // The provider may already have been destroyed (Unity null)
        if (dragPositionProvider is UnityEngine.Object unityObject && unityObject == null)
        {
            return;
        }

        if (dragPositionProvider is IDragEventSender dragEventSender)
        {
            dragEventSender.onPositionChanged -= OnDrag;
        }
        if (dragPositionProvider is IDragLimitable dragLimitable)
        {
            dragLimitable.RemoveDragLimiter(this);
        }
    }


    public void ApplyDragLimits(IDragPositionProvider provider, ref float minX, ref float maxX)
    {
        if (!limitDrag)
        {
            return;
        }

        // The background must never become narrower than the fill image
        float fillImageSizeX = fillImage.rectTransform.sizeDelta.x;

        if (provider == dragPositionProviderLeft)
        {
            float rightBound = dragPositionProviderRight.XPosition - (dragPositionProviderRight.XSize * 0.5f);
            maxX = Mathf.Min(maxX, rightBound - fillImageSizeX - (dragPositionProviderLeft.XSize * 0.5f));
        }
        else if (provider == dragPositionProviderRight)
        {
            float leftBound = dragPositionProviderLeft.XPosition + (dragPositionProviderLeft.XSize * 0.5f);
            minX = Mathf.Max(minX, leftBound + fillImageSizeX + (dragPositionProviderRight.XSize * 0.5f));
        }
    }


    private void OnDrag(object sender, EventArgs args)
    {
        SetBackgroundImagePositionAndSize();
        UpdateFillImagePositionAndSize();
        // UpdateFillAmount();
    }


    private void SetBackgroundImagePositionAndSize()
    {
        float leftBound = dragPositionProviderLeft.XPosition + (dragPositionProviderLeft.XSize * 0.5f);
        float rightBound = dragPositionProviderRight.XPosition - (dragPositionProviderRight.XSize * 0.5f);
        float middlePoint = (leftBound + rightBound) * 0.5f;
        backgroundImage.rectTransform.localPosition = new Vector3(middlePoint, dragPositionProviderLeft.YPosition, 0f);

        float distance = Mathf.Abs(leftBound - rightBound);
        backgroundImage.rectTransform.sizeDelta = new Vector2(distance, backgroundImage.rectTransform.sizeDelta.y);
    }


    private void InitFillImagePositionAndSize()
    {
        // fillImage.rectTransform.sizeDelta = new Vector2(backgroundImage.rectTransform.sizeDelta.x * fillAmount, backgroundImage.rectTransform.sizeDelta.y);
        // UpdateFillAmount();

        float imageSizeX = fuelQuantity.Quantity * totalFieldX;
        Debug.Log("Image size X: " + imageSizeX);
        fillImage.rectTransform.sizeDelta = new Vector2(imageSizeX, backgroundImage.rectTransform.sizeDelta.y);
    }


    private void UpdateFillImagePositionAndSize()
    {
        float backgroundImageSizeX = backgroundImage.rectTransform.sizeDelta.x;
        float fillImageSizeX = fillImage.rectTransform.sizeDelta.x;
        if (fillImageSizeX > backgroundImageSizeX)
        {
            fillImageSizeX = backgroundImageSizeX;
            fillImage.rectTransform.sizeDelta = new(fillImageSizeX, fillImage.rectTransform.sizeDelta.y);
        }
    }


    // private void UpdateFillAmount()
    // {
    //     float backgroundImageSizeX = backgroundImage.rectTransform.sizeDelta.x;
    //     float fillImageSizeX = fillImage.rectTransform.sizeDelta.x;
    //     fillAmount = fillImageSizeX / backgroundImageSizeX;
    //     // Debug.Log($"New fill amount for image {gameObject.name}: {fillAmount}.");
    // }
}
