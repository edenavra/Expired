using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;
using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using Image = UnityEngine.UI.Image;


namespace UI
{
    public class ReloadScreen : MonoBehaviour
    {
        
        [SerializeField] private GameLayers gameLayers;
        
        
        [Header("Screen Blur Settings")]
        [SerializeField][Range(0f, 1f)] private float chosenBlurForScreen;
        [SerializeField] private Ease fadeEaseForScreen = Ease.Linear;
        [SerializeField] private float fadeDurationForScreen;
        
        [Header("Message Blur Settings")]
        [SerializeField] private Ease fadeEaseForMessage = Ease.Linear;
        [SerializeField] private float fadeDurationForMessage;
        
        [Header("Winnig/Losing Image Blur Settings")]
        [SerializeField] private Ease fadeEaseForFinalImage = Ease.Linear;
        [SerializeField] private float fadeDurationForFinalImage;
        
        [Header("Game Objects")]
        [SerializeField] private Image blurImage; 
        [SerializeField] private TextMeshProUGUI message;
        [SerializeField] private Image winScreen;
        [SerializeField] private Image loseScreen;
        private bool _finishedFade = false;
        private bool _didTutorial;


        void Start()
        {
            GameManager.Instance.UpdateReloadScreen(this);
        }
    
        void Update()
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame && _finishedFade)
            {
                if(GameManager.Instance.DidTutorial())
                    SceneManager.LoadScene(gameLayers.gameSceneNumber);
                else
                    SceneManager.LoadScene(gameLayers.tutorialSceneNumber);
            }
        }

        public void Activate(ScreenTexts textToRender)
        {
            
            message.text = textToRender.GetText();
            gameObject.SetActive(true);
            blurImage.DOFade(chosenBlurForScreen, fadeDurationForScreen).SetEase(fadeEaseForScreen);
            message.DOFade(1f, fadeDurationForMessage).SetEase(fadeEaseForMessage);
            
            if(textToRender == ScreenTexts.Victory) winScreen.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage).OnComplete(() => _finishedFade = true);
            else loseScreen.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage).OnComplete(() => _finishedFade = true);
            
        }

        
    }
}
