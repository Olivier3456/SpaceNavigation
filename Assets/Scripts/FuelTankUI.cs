using UnityEngine;
using System;
using UnityEngine.UI;

public class FuelTankUI : MonoBehaviour //, IDragLimiter
{
    // [SerializeField] private Image backgroundImage;
    [SerializeField] private Image image;

    // [SerializeField] private bool limitDrag = true;

    private IDragPositionProvider dragPositionProviderLeft;
    private IDragPositionProvider dragPositionProviderRight;

    private FuelManager fuelManager;
    private FuelTank fuelTank;


    private float totalFieldX;


    // public float FillAmountNormalized
    // {
    //     get
    //     {
    //         float backgroundImageSizeX = backgroundImage.rectTransform.sizeDelta.x;
    //         float fillImageSizeX = image.rectTransform.sizeDelta.x;
    //         float threshold = 0.00001f;

    //         if (backgroundImageSizeX <= threshold)
    //         {
    //             return 0f;
    //         }
    //         if (fillImageSizeX <= threshold)
    //         {
    //             return 1f;
    //         }
    //         return backgroundImageSizeX / fillImageSizeX;
    //     }
    // }


    // public bool LimitDrag
    // {
    //     get => limitDrag;
    //     set => limitDrag = value;
    // }


    public void Init(IDragPositionProvider dragPositionProviderLeft,
                     IDragPositionProvider dragPositionProviderRight,
                     float totalFieldX,
                     FuelManager fuelManager,
                     FuelTank fuelTank)
    {
        this.dragPositionProviderLeft = dragPositionProviderLeft;
        this.dragPositionProviderRight = dragPositionProviderRight;

        this.fuelManager = fuelManager;
        this.fuelTank = fuelTank;

        this.totalFieldX = totalFieldX;

        if (dragPositionProviderLeft is IDragEventSender dragEventSenderLeft)
        {
            dragEventSenderLeft.onPositionChanged += OnDrag;
        }
        if (dragPositionProviderRight is IDragEventSender dragEventSenderRight)
        {
            dragEventSenderRight.onPositionChanged += OnDrag;
        }

        // if (dragPositionProviderLeft is IDragLimitable dragLimitableLeft)
        // {
        //     dragLimitableLeft.AddDragLimiter(this);
        // }
        // if (dragPositionProviderRight is IDragLimitable dragLimitableRight)
        // {
        //     dragLimitableRight.AddDragLimiter(this);
        // }

        image.color = fuelTank.fuelTypeSO.value.color;

        // SetBackgroundImagePositionAndSize();
        // InitImagePositionAndSize();
        UpdateImagePosition();
        UpdateImageSize();

        fuelTank.onFuelQuantityChanged += OnFuelLevelChanged;
    }


    private void OnDestroy()
    {
        // Unregister(dragPositionProviderLeft);
        // Unregister(dragPositionProviderRight);

        fuelTank.onFuelQuantityChanged -= OnFuelLevelChanged;
    }


    private void OnFuelLevelChanged(object sender, FuelTank arg)
    {
        UpdateImageSize();
    }


    // private void Unregister(IDragPositionProvider dragPositionProvider)
    // {
    //     // The provider may already have been destroyed (Unity null)
    //     if (dragPositionProvider is UnityEngine.Object unityObject && unityObject == null)
    //     {
    //         return;
    //     }

    //     if (dragPositionProvider is IDragEventSender dragEventSender)
    //     {
    //         dragEventSender.onPositionChanged -= OnDrag;
    //     }
    //     if (dragPositionProvider is IDragLimitable dragLimitable)
    //     {
    //         dragLimitable.RemoveDragLimiter(this);
    //     }
    // }


    // public void ApplyDragLimits(IDragPositionProvider provider, ref float minX, ref float maxX)
    // {
    //     if (!limitDrag)
    //     {
    //         return;
    //     }

    //     // The background must never become narrower than the fill image
    //     float fillImageSizeX = fillImage.rectTransform.sizeDelta.x;

    //     if (provider == dragPositionProviderLeft)
    //     {
    //         float rightBound = dragPositionProviderRight.XPosition - (dragPositionProviderRight.XSize * 0.5f);
    //         maxX = Mathf.Min(maxX, rightBound - fillImageSizeX - (dragPositionProviderLeft.XSize * 0.5f));
    //     }
    //     else if (provider == dragPositionProviderRight)
    //     {
    //         float leftBound = dragPositionProviderLeft.XPosition + (dragPositionProviderLeft.XSize * 0.5f);
    //         minX = Mathf.Max(minX, leftBound + fillImageSizeX + (dragPositionProviderRight.XSize * 0.5f));
    //     }
    // }


    private void OnDrag(object sender, EventArgs args)
    {
        // SetBackgroundImagePositionAndSize();
        UpdateImagePosition();
        UpdateImageSize();
    }


    // private void SetBackgroundImagePositionAndSize()
    // {
    //     float leftBound = dragPositionProviderLeft.XPosition + (dragPositionProviderLeft.XSize * 0.5f);
    //     float rightBound = dragPositionProviderRight.XPosition - (dragPositionProviderRight.XSize * 0.5f);
    //     float middlePoint = (leftBound + rightBound) * 0.5f;
    //     backgroundImage.rectTransform.localPosition = new Vector3(middlePoint, dragPositionProviderLeft.YPosition, 0f);

    //     float distance = Mathf.Abs(leftBound - rightBound);
    //     backgroundImage.rectTransform.sizeDelta = new Vector2(distance, backgroundImage.rectTransform.sizeDelta.y);
    // }


    // private void InitImagePositionAndSize()
    // {
    //     float imageSizeX = fuelTank.Quantity * totalFieldX;
    //     Debug.Log("Image size X: " + imageSizeX);
    //     image.rectTransform.sizeDelta = new Vector2(imageSizeX, backgroundImage.rectTransform.sizeDelta.y);
    // }


    private void UpdateImagePosition()
    {
        float xPosition = (dragPositionProviderLeft.XPosition + dragPositionProviderRight.XPosition) * 0.5f; // TODO: take the bound of position providers instead of their position. Add this in the IDragPositionProvider
        image.rectTransform.anchoredPosition = new Vector2(xPosition, image.rectTransform.anchoredPosition.y);
    }
    private void UpdateImageSize()
    {
        float xSize = fuelTank.Quantity * totalFieldX;
        image.rectTransform.sizeDelta = new Vector2(xSize, image.rectTransform.sizeDelta.y);
    }
}
