using Sirenix.OdinInspector;
using UnityEngine;

public class GaugeUiConverter : MonoBehaviour
{
    public static GaugeUiConverter Instance { get; private set; }


    [SerializeField, Required] private BasePositionProvider positionProviderLeft;
    [SerializeField, Required] private BasePositionProvider positionProviderRight;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            return;
        }
        Destroy(this);
    }


    public float GaugeValueToUIPosition(float gaugeValue)
    {
        float t = gaugeValue;
        return Mathf.Lerp(GaugeLeftBound, GaugeRightBound, t);
    }


    public float UiPositionToGaugeValue(float uiPosition)
    {
        return Mathf.InverseLerp(GaugeLeftBound, GaugeRightBound, uiPosition);
    }


    public float TotalGaugeSizeX => Mathf.Abs(GaugeLeftBound - GaugeRightBound);

    public float GaugeLeftBound => positionProviderLeft.RightBound;

    public float GaugeRightBound => positionProviderRight.LeftBound;

    public float UiYPosition => positionProviderLeft.YPosition;



    private void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }
        Instance = null;
    }
}
