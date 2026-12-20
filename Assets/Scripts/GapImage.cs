using UnityEngine;
using System;
using UnityEngine.UI;

public class GapImage : MonoBehaviour
{
    [SerializeField] private RectTransform rectTransform;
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
            SetFillImagePositionAndSize();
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
        SetFillImagePositionAndSize();
    }


    private void OnDrag(object sender, EventArgs args)
    {
        SetBackgroundImagePositionAndSize();
        SetFillImagePositionAndSize();
    }


    private void SetBackgroundImagePositionAndSize()
    {
        float middlePoint = (dragPositionProviderRight.XPosition + dragPositionProviderLeft.XPosition) * 0.5f;
        rectTransform.localPosition = new Vector3(middlePoint, dragPositionProviderLeft.YPosition, 0f);

        float distance = Mathf.Abs(dragPositionProviderRight.XPosition - dragPositionProviderLeft.XPosition);
        rectTransform.sizeDelta = new Vector2(distance, rectTransform.sizeDelta.y);
    }

    private void SetFillImagePositionAndSize()
    {
        fillImage.rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x * fillAmount, rectTransform.sizeDelta.y);
    }
}
