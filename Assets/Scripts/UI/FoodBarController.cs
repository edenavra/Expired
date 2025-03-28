using UnityEngine;
using UnityEngine.UI;

public class FoodBarController : MonoBehaviour
{
    [SerializeField] private Slider foodSlider;

    public void SetFoodValue(int newFat)
    {
        foodSlider.value = newFat;
    }
}