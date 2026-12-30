using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScoreManager : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField, Required] private float score;
    [SerializeField, Required] private ShipMovement shipMovement;
    [SerializeField, Required] private FuelManager fuelManager;
    [SerializeField, Required] private float scoreForFuelQuantity = 100f;
    [SerializeField, Required] private float scoreAddRate = 100f;
    [SerializeField, Required] private TextMeshProUGUI scoreText;

    public float Score => score;

    private bool isButtonClicked;


    private void Update()
    {
        if (!isButtonClicked)
        {
            return;
        }

        float scoreToAdd = GetAddableScoreValue();

        if (scoreToAdd == 0f)
        {
            return;
        }

        score += scoreToAdd;
        shipMovement.FuelPointStandingOn.ReduceFuelQuantity(scoreToAdd / scoreForFuelQuantity);

        scoreText.SetText(score.ToString("0"));
    }


    private float GetAddableScoreValue()
    {
        if (shipMovement.FuelPointStandingOn == null) // Should never be the case here.
        {
            // Debug.Log("No fuel point.");
            return 0f;
        }

        if (shipMovement.FuelPointStandingOn.Data.fuelTypeSO.value.type != FuelType.Type.White)
        {
            // Debug.Log("Fuel point is not white.");
            return 0f;
        }

        float addableScoreValue = Mathf.Min(Time.deltaTime * scoreAddRate,
                                            shipMovement.FuelPointStandingOn.CurrentFuelQuantity);
        return Mathf.Max(0f, addableScoreValue);

    }


    public void OnPointerDown(PointerEventData eventData)
    {
        isButtonClicked = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isButtonClicked = false;
    }
}
