using System;
using UnityEngine;


[Serializable]
public class FuelTank
{
    public FuelTypeSO fuelTypeSO;
    [SerializeField, Range(0f, 1f)] private float fillAmount = 0.1f;
    [SerializeField] private bool isLocked;
    public bool IsLocked => isLocked;

    public FuelTankSeparator SeparatorLeft { get; private set; }
    public FuelTankSeparator SeparatorRight { get; private set; }


    public event EventHandler<float> onFuelAmountChanged;
    public event EventHandler<float> onFuelMaxAmountChanged;


    public void SetSeparatorLeft(FuelTankSeparator separatorLeft)
    {
        SeparatorLeft = separatorLeft;
        SeparatorLeft.onValueChanged += OnLeftSeparatorValueChanged;
    }
    public void SetSeparatorRight(FuelTankSeparator separatorRight)
    {
        SeparatorRight = separatorRight;
        SeparatorRight.onValueChanged += OnRightSeparatorValueChanged;
    }


    private void OnLeftSeparatorValueChanged(object sender, float e)
    {
        onFuelMaxAmountChanged?.Invoke(this, MaxAmount);
    }
    private void OnRightSeparatorValueChanged(object sender, float e)
    {
        onFuelMaxAmountChanged?.Invoke(this, MaxAmount);
    }


    public float EmptyAmount => MaxAmount - fillAmount;


    public float FillAmount
    {
        get => fillAmount;
        set
        {
            if (value == fillAmount)
            {
                return;
            }

            float previousValue = fillAmount;
            fillAmount = Mathf.Min(value, MaxAmount);

            if (previousValue == fillAmount)
            {
                return;
            }

            onFuelAmountChanged?.Invoke(this, fillAmount);
        }
    }


    public float LeftBound
    {
        get
        {
            if (SeparatorLeft == null)
            {
                return 0f;
            }
            else
            {
                return SeparatorLeft.Value;
            }
        }
    }
    public float RightBound
    {
        get
        {
            if (SeparatorRight == null)
            {
                return 1f;
            }
            else
            {
                return SeparatorRight.Value;
            }
        }
    }


    public float MaxAmount
    {
        get
        {
            return RightBound - LeftBound;
        }
    }
}