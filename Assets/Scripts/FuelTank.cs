using System;
using UnityEngine;


[Serializable]
public class FuelTank
{
    public FuelTypeSO fuelTypeSO;
    [SerializeField, Range(0f, 1f)] private float fillAmount = 0.1f;
    [SerializeField] private bool isLocked;
    public bool IsLocked => isLocked;

    private FuelTankSeparator separatorLeft;
    private FuelTankSeparator separatorRight;


    public event EventHandler<float> onFuelAmountChanged;
    public event EventHandler<float> onFuelMaxAmountChanged;


    public void SetSeparatorLeft(FuelTankSeparator separatorLeft)
    {
        this.separatorLeft = separatorLeft;
        separatorLeft.onValueChanged += OnLeftSeparatorValueChanged;
    }
    public void SetSeparatorRight(FuelTankSeparator separatorRight)
    {
        this.separatorRight = separatorRight;
        this.separatorRight.onValueChanged += OnRightSeparatorValueChanged;
    }


    private void OnLeftSeparatorValueChanged(object sender, float e)
    {
        FillAmount = Mathf.Clamp(FillAmount, 0f, MaxAmount);
        onFuelMaxAmountChanged?.Invoke(this, MaxAmount);
    }
    private void OnRightSeparatorValueChanged(object sender, float e)
    {
        FillAmount = Mathf.Clamp(FillAmount, 0f, MaxAmount);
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
            fillAmount = Mathf.Clamp(value, 0f, MaxAmount);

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
            if (separatorLeft == null)
            {
                return 0f;
            }
            else
            {
                return separatorLeft.Value;
            }
        }
    }
    public float RightBound
    {
        get
        {
            if (separatorRight == null)
            {
                return 1f;
            }
            else
            {
                return separatorRight.Value;
            }
        }
    }


    public float FuelTankCenter
    {
        get
        {
            return Mathf.Abs(RightBound + LeftBound) * 0.5f;
        }
    }


    /// <summary>
    /// The right bound of the fuel inside the fuel tank.
    /// </summary>
    public float FuelRightBound
    {
        get
        {
            return FuelTankCenter + (FillAmount * 0.5f);
        }
    }
    /// <summary>
    /// The left bound of the fuel inside the fuel tank.
    /// </summary>
    public float FuelLeftBound
    {
        get
        {
            return FuelTankCenter - (FillAmount * 0.5f);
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