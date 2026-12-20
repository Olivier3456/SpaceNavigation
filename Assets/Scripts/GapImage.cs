using UnityEngine;
using System;
using UnityEngine.UI;

public class GapImage : MonoBehaviour
{
    // [SerializeField] private RectTransform rectTransform;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image fillImage;
    [SerializeField, Range(0f, 1f)] private float fillAmount = 0.5f;



    private IDragPositionProvider dragPositionProviderLeft;
    private IDragPositionProvider dragPositionProviderRight;


    public float FillAmount
    {
        get => fillAmount;
        set
        {
            fillAmount = value;
            InitFillImagePositionAndSize();
        }
    }


    public void Init(IDragPositionProvider dragPositionProviderLeft,
                     IDragPositionProvider dragPositionProviderRight,
                     Color color)
    {
        this.dragPositionProviderLeft = dragPositionProviderLeft;
        this.dragPositionProviderRight = dragPositionProviderRight;

        if (dragPositionProviderLeft is IDragEventSender dragEventSenderLeft)
        {
            dragEventSenderLeft.onPositionChanged += OnDrag;
        }
        if (dragPositionProviderRight is IDragEventSender dragEventSenderRight)
        {
            dragEventSenderRight.onPositionChanged += OnDrag;
        }

        fillImage.color = color;

        SetBackgroundImagePositionAndSize();
        InitFillImagePositionAndSize();
    }


    private void OnDrag(object sender, EventArgs args)
    {
        SetBackgroundImagePositionAndSize();
        UpdateFillImagePositionAndSize();
        UpdateFillAmountAfterDrag();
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
        fillImage.rectTransform.sizeDelta = new Vector2(backgroundImage.rectTransform.sizeDelta.x * fillAmount, backgroundImage.rectTransform.sizeDelta.y);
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


    private void UpdateFillAmountAfterDrag()
    {
        float backgroundImageSizeX = backgroundImage.rectTransform.sizeDelta.x;
        float fillImageSizeX = fillImage.rectTransform.sizeDelta.x;
        fillAmount = fillImageSizeX / backgroundImageSizeX;
        Debug.Log($"New fill amount for image {gameObject.name}: {fillAmount}.");
    }
}
