using System;
using Player;
using UnityEngine;
using UnityEngine.UI;

public class FoodBarController : MonoBehaviour
{
    [SerializeField] private Slider foodSlider;

    public void Start()
    {
        foodSlider.minValue = (int)SickStates.NotSick;
        foodSlider.maxValue = (int)SickStates.VerySick;
    }

    public void SetFoodValue(PlayerData playerData)
    {
        foodSlider.value = (int)playerData.GetCurrentState();
    }
}