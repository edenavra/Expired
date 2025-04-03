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
        
        // [Header("Message Blur Settings")]
        // [SerializeField] private Ease fadeEaseForMessage = Ease.Linear;
        // [SerializeField] private float fadeDurationForMessage;
        
        [Header("Winnig/Losing Image Blur Settings")]
        [SerializeField] private Ease fadeEaseForFinalImage = Ease.Linear;
        [SerializeField] private float fadeDurationForFinalImage;
        
        [Header("Game Objects")]
        [SerializeField] private Image blurImage; 
        [SerializeField] private TextMeshProUGUI message;
        [SerializeField] private Image winScreen;
        [SerializeField] private Image loseScreen;
        [SerializeField] private Button winButton;
        [SerializeField] private Button loseButton;
        [SerializeField] private GameObject winObjects;
        [SerializeField] private GameObject loseObjects;
        private bool _finishedFade = false;
        private bool _didTutorial;
        private ScreenTexts _gameResult;


        void Start()
        {
            GameManager.Instance.UpdateReloadScreen(this);
            winButton.onClick.AddListener(LoadGamePlayerWon);
            loseButton.onClick.AddListener(LoadGamePlayerLose);
        }

        private void LoadGamePlayerLose()
        {
            Debug.Log("Loading game player losing...");
            if (_gameResult != ScreenTexts.Victory && _finishedFade)
            {
                if(GameManager.Instance.DidTutorial())
                    SceneManager.LoadScene(gameLayers.gameSceneNumber);
                else
                    SceneManager.LoadScene(gameLayers.tutorialSceneNumber);
            }
        }

        private void LoadGamePlayerWon()
        {
            Debug.Log("Game Player Won");
            if (_gameResult == ScreenTexts.Victory && _finishedFade)
            {
                if(GameManager.Instance.DidTutorial())
                    SceneManager.LoadScene(gameLayers.gameSceneNumber);
                else
                    SceneManager.LoadScene(gameLayers.tutorialSceneNumber);
            }
        }

       

        public void Activate(ScreenTexts textToRender)
        {
            _gameResult = textToRender;
            message.text = textToRender.GetText();
            gameObject.SetActive(true);
            blurImage.DOFade(chosenBlurForScreen, fadeDurationForScreen).SetEase(fadeEaseForScreen);
            
            // message.DOFade(1f, fadeDurationForMessage).SetEase(fadeEaseForMessage);

            if (textToRender == ScreenTexts.Victory)
            {
                winObjects.SetActive(true);
                winScreen.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage).OnComplete(() => _finishedFade = true);
                winButton.image.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage);
            }
            else
            {
                loseObjects.SetActive(true);
                loseScreen.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage).OnComplete(() => _finishedFade = true);
                loseButton.image.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage);
            }
            
        }

        
    }
}
