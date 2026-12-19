using UnityEngine;

public class BasePositionProvider : MonoBehaviour, IDragPositionProvider
{
    [SerializeField] private RectTransform rectTransform;
    
    public float XSize => rectTransform.sizeDelta.x;
    public float XPosition => rectTransform.localPosition.x;
}
