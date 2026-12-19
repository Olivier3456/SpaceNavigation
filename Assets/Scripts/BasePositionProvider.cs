using System;
using UnityEngine;

public class BasePositionProvider : MonoBehaviour, IDragPositionProvider
{
    [SerializeField] protected RectTransform rectTransform;

    public float XSize => rectTransform.sizeDelta.x;
    public float XPosition => rectTransform.localPosition.x;
    public float YPosition => rectTransform.localPosition.y;

}
