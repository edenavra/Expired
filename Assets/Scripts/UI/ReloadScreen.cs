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
        private static readonly int Vector1Ccd8714A = Shader.PropertyToID("Vector1_CCD8714A");

        [SerializeField] private GameLayers gameLayers;
        
        
        [Header("Screen Blur Settings")]
        [SerializeField][Range(0f, 5f)] private float chosenBlurForScreen;
        [SerializeField] private Ease fadeEaseForScreen = Ease.Linear;
        [SerializeField] private float fadeDurationForScreen;
        
        // [Header("Message Blur Settings")]
        // [SerializeField] private Ease fadeEaseForMessage = Ease.Linear;
        // [SerializeField] private float fadeDurationForMessage;
        
        [Header("Winnig/Losing Image Blur Settings")]
        [SerializeField] private Ease fadeEaseForFinalImage = Ease.Linear;
        [SerializeField] private float fadeDurationForFinalImage;
        
        [Header("Game Objects")]
        [SerializeField] private Material blurMaterial; 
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
            blurMaterial.SetFloat(Vector1Ccd8714A, 0f);
            GameManager.Instance.UpdateReloadScreen(this);
            winButton.onClick.AddListener(LoadGame);
            loseButton.onClick.AddListener(LoadGame);
        }

        private void LoadGame()
        {
            blurMaterial.SetFloat(Vector1Ccd8714A, 0f);
            if(GameManager.Instance.DidTutorial())
                SceneManager.LoadScene(gameLayers.gameSceneNumber);
            else
                SceneManager.LoadScene(gameLayers.tutorialSceneNumber);
        }
        

       

        public void Activate(ScreenTexts textToRender)
        {
            _gameResult = textToRender;
            message.text = textToRender.GetText();
            gameObject.SetActive(true);
            blurMaterial.SetFloat(Vector1Ccd8714A, 0f);

            DOTween.To(
                () => blurMaterial.GetFloat(Vector1Ccd8714A),
                x => blurMaterial.SetFloat(Vector1Ccd8714A, x),
                chosenBlurForScreen,
                fadeDurationForScreen
            ).SetEase(fadeEaseForScreen);
            
            // message.DOFade(1f, fadeDurationForMessage).SetEase(fadeEaseForMessage);

            if (textToRender == ScreenTexts.Victory)
            {
                winObjects.SetActive(true);
                winScreen.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage);
                winButton.image.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage)
                    .OnComplete(() => winButton.interactable = true);
            }
            else
            {
                loseObjects.SetActive(true);
                loseScreen.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage);
                loseButton.image.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage).OnComplete(() => loseButton.interactable = true);
            }
            
        }

        
    }
}
