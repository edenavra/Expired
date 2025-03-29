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

    private float startX;
    private float endX;
    private float totalDistance;

    void Start()
    {
        startX = mold.position.x;  
        endX = prize.position.x;  
        totalDistance = endX - startX; 

        moldIcon.anchoredPosition = new Vector2(0, moldIcon.anchoredPosition.y);
        prizeIcon.anchoredPosition = new Vector2(progressBar.rect.width, prizeIcon.anchoredPosition.y); 
    }

    void Update()
    {
        UpdateProgress();
    }

    void UpdateProgress()
    {
        float playerProgress = Mathf.Clamp01((player.position.x - startX) / totalDistance);
        float moldProgress = Mathf.Clamp01((mold.position.x - startX) / totalDistance);

        playerIcon.anchoredPosition = new Vector2(playerProgress * progressBar.rect.width, playerIcon.anchoredPosition.y);
        moldIcon.anchoredPosition = new Vector2(moldProgress * progressBar.rect.width, moldIcon.anchoredPosition.y);

        playerProgressBar.fillAmount = playerProgress;
        moldProgressBar.fillAmount = moldProgress;
    }
    
    void LateUpdate()
    {
        prizeIcon.anchoredPosition = new Vector2(progressBar.rect.width, prizeIcon.anchoredPosition.y);
    }

}

