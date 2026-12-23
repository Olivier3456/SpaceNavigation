using System;
using UnityEngine;


[Serializable]
public class FuelTank
{
    public FuelTypeSO fuelTypeSO;
    [SerializeField, Range(0f, 1f)] private float fillAmount = 0.1f;
    [SerializeField] private bool isLocked;
    public bool IsLocked => isLocked;

    public FuelTankSeparator separatorLeft;
    public FuelTankSeparator separatorRight;

    public event EventHandler<FuelTank> onFuelAmountChanged;
    public event EventHandler<FuelTank> onFuelMaxAmountChanged;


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

            onFuelAmountChanged?.Invoke(this, this);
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
                return separatorLeft.value;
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
                return separatorRight.value;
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