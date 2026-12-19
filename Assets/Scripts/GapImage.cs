using UnityEngine;
using System;
using UnityEngine.UI;

public class GapImage : MonoBehaviour
{
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private Image image;

    private IDragPositionProvider dragPositionProviderLeft;
    private IDragPositionProvider dragPositionProviderRight;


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

        image.color = color;

        SetPositionAndSize();
    }


    private void OnDrag(object sender, EventArgs args)
    {
        SetPositionAndSize();
    }


    private void SetPositionAndSize()
    {
        float middlePoint = (dragPositionProviderRight.XPosition + dragPositionProviderLeft.XPosition) * 0.5f;
        rectTransform.localPosition = new Vector3(middlePoint, dragPositionProviderLeft.YPosition, 0f);

        float distance = Mathf.Abs(dragPositionProviderRight.XPosition - dragPositionProviderLeft.XPosition);
        rectTransform.sizeDelta = new Vector2(distance, rectTransform.sizeDelta.y);
    }
}
