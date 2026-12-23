using System;
using UnityEngine;

public class BasePositionProvider : MonoBehaviour, IDragPositionProvider
{
    [SerializeField] protected RectTransform rectTransform;

    public float XSize => rectTransform.sizeDelta.x;
    public float XPosition => rectTransform.localPosition.x;
    public float YPosition => rectTransform.localPosition.y;


    public float LeftBound => XPosition - (XSize * 0.5f);
    public float RightBound => XPosition + (XSize * 0.5f);
}
