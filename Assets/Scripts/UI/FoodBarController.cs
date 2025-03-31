using Player;
using UnityEngine;
using UnityEngine.UI;

public class FoodBarController : MonoBehaviour
{
    [SerializeField] private Slider foodSlider;
    

    public void SetFoodValue(PlayerData playerData)
    {
        foodSlider.value = playerData.PlayerHeavy;
        foodSlider.maxValue = playerData.MaxPlayerHeavy;
    }
}