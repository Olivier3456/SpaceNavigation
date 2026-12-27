using System;
using UnityEngine;


[Serializable]
public class FuelTank
{
    public FuelTypeSO fuelTypeSO;
    [SerializeField, Range(0f, 1f)] private float fillAmount = 0.1f;
    [SerializeField] private bool isLocked;
    public bool IsLocked
    {
        get => isLocked;
        set
        {
            if (value == isLocked) return;
            isLocked = value;
            onLockValueChanged?.Invoke(this, isLocked);
        }
    }

    private FuelTankSeparator separatorLeft;
    private FuelTankSeparator separatorRight;


    public event EventHandler<float> onFuelAmountChanged;
    public event EventHandler<float> onFuelMaxAmountChanged;
    public event EventHandler<bool> onLockValueChanged;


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
        // FillAmount = Mathf.Clamp(FillAmount, 0f, MaxAmount);
        ClampFillAmount();
        onFuelMaxAmountChanged?.Invoke(this, MaxAmount);
    }
    private void OnRightSeparatorValueChanged(object sender, float e)
    {
        // FillAmount = Mathf.Clamp(FillAmount, 0f, MaxAmount);
        ClampFillAmount();
        onFuelMaxAmountChanged?.Invoke(this, MaxAmount);
    }


    public float EmptyAmount => MaxAmount - FillAmount;


    public float FillAmount
    {
        get
        {
            return fillAmount;
        }
        set
        {
            float previousValue = fillAmount;
            fillAmount = value;
            bool fillAmountClamped = ClampFillAmount();
            if (!fillAmountClamped && previousValue != fillAmount)
            {
                onFuelAmountChanged?.Invoke(this, fillAmount);
            }
        }
    }

    private bool ClampFillAmount()
    {
        float clampedFillAmount = Mathf.Clamp(fillAmount, 0f, MaxAmount);
        if (fillAmount != clampedFillAmount)
        {
            fillAmount = clampedFillAmount;
            onFuelAmountChanged?.Invoke(this, fillAmount);
            return true;
        }
        return false;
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


    public float Center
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
            return Center + (FillAmount * 0.5f);
        }
    }
    /// <summary>
    /// The left bound of the fuel inside the fuel tank.
    /// </summary>
    public float FuelLeftBound
    {
        get
        {
            return Center - (FillAmount * 0.5f);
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