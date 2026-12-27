using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class FuelTankLockUI : MonoBehaviour
{
    [SerializeField] private FuelTankUI fuelTankUI;
    [SerializeField] private Button button;
    [SerializeField] private Image buttonImage;
    [SerializeField] private Sprite spriteLocked;
    [SerializeField] private Sprite spriteUnlocked;


    private void OnEnable()
    {
        button.onClick.AddListener(OnButtonClicked);
    }
    private void OnDisable()
    {
        button.onClick.RemoveListener(OnButtonClicked);
    }

    private void Start()
    {
        fuelTankUI.FuelTank.onLockValueChanged += OnFuelTankLockValueChanged;
        RefreshSprite();
    }


    private void OnFuelTankLockValueChanged(object sender, bool e)
    {
        RefreshSprite();
    }


    private void RefreshSprite()
    {
        buttonImage.sprite = fuelTankUI.FuelTank.IsLocked ? spriteLocked : spriteUnlocked;
    }

    private void OnButtonClicked()
    {
        fuelTankUI.FuelTank.IsLocked = !fuelTankUI.FuelTank.IsLocked;
    }

    private void OnDestroy()
    {
        fuelTankUI.FuelTank.onLockValueChanged -= OnFuelTankLockValueChanged;
    }
}
