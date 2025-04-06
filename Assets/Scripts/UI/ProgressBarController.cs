using UnityEngine;
using UnityEngine.UI;

public class ProgressBarController : MonoBehaviour
{
    [SerializeField] private Transform player;   
    [SerializeField] private Transform mold;    
    [SerializeField] private Transform prize;  

    [SerializeField] private RectTransform playerIcon;
    [SerializeField] private RectTransform moldIcon;
    [SerializeField] private RectTransform prizeIcon;
    [SerializeField] private RectTransform progressBar;

    [SerializeField] private Image playerProgressBar; 
    [SerializeField] private Image moldProgressBar;
    [SerializeField] private Image sliderBorder;
    private int buffer = 20;

    private float startX;
    private float endX;
    private float totalDistance;

    private bool moldIsActive = false;

    void Start()
    {
        startX = (mold != null && mold.gameObject.activeInHierarchy) ? mold.position.x : 0f;
        endX = prize.position.x;
        totalDistance = endX - startX;

        if (prizeIcon != null)
            prizeIcon.anchoredPosition = new Vector2(progressBar.rect.width - buffer, prizeIcon.anchoredPosition.y);

        if (moldIcon != null)
            moldIcon.anchoredPosition = new Vector2(buffer, moldIcon.anchoredPosition.y);

        sliderBorder.rectTransform.sizeDelta = progressBar.sizeDelta;
        sliderBorder.rectTransform.anchoredPosition = progressBar.anchoredPosition;

        moldIsActive = mold != null && mold.gameObject.activeInHierarchy;
    }

    void Update()
    {
        if (!moldIsActive && mold != null && mold.gameObject.activeInHierarchy)
        {
            moldIsActive = true;
            startX = mold.position.x;
            totalDistance = endX - startX;
        }

        UpdateProgress();
    }

    void UpdateProgress()
    {
        float playerProgress = Mathf.Clamp01((player.position.x - startX) / totalDistance);
        playerIcon.anchoredPosition = new Vector2(playerProgress * progressBar.rect.width, playerIcon.anchoredPosition.y);
        playerProgressBar.fillAmount = Mathf.Clamp01(playerProgress + 0.01f);

        if (moldIsActive)
        {
            float moldProgress = Mathf.Clamp01((mold.position.x - startX) / totalDistance);
            moldIcon.anchoredPosition = new Vector2(moldProgress * progressBar.rect.width, moldIcon.anchoredPosition.y);
            moldProgressBar.fillAmount = Mathf.Clamp01(moldProgress + 0.01f);
        }
        else
        {
            moldIcon.anchoredPosition = new Vector2(buffer, moldIcon.anchoredPosition.y);
            moldProgressBar.fillAmount = 0;
        }
    }

    void LateUpdate()
    {
        if (prizeIcon != null)
            prizeIcon.anchoredPosition = new Vector2(progressBar.rect.width - buffer, prizeIcon.anchoredPosition.y);
    }
}
