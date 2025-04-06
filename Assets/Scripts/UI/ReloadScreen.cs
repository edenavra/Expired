using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;
using Enemies.Ovesh;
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
        
        [Header("Message Blur Settings")]
        [SerializeField] private Ease fadeEaseForMessage = Ease.Linear;
        [SerializeField] private float fadeDurationForMessage;
        
        [Header("Winnig/Losing Image Blur Settings")]
        [SerializeField] private Ease fadeEaseForFinalImage = Ease.Linear;
        [SerializeField] private float fadeDurationForFinalImage;
        
        [Header("Game Objects")]
        [SerializeField] private Material blurMaterial; 
        [SerializeField] private TextMeshProUGUI loseMessage;
        [SerializeField] private TextMeshProUGUI winMessage;
        [SerializeField] private Image winLettering;
        [SerializeField] private Image loseLettering;
        [SerializeField] private Image winScreen;
        [SerializeField] private Image loseScreen;
        [SerializeField] private Button winButton;
        [SerializeField] private Button loseButton;
        [SerializeField] private GameObject winObjects;
        [SerializeField] private GameObject loseObjects;
        [SerializeField] private OveshScript oveshScript;
        private bool _didTutorial;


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
            SoundManager.Instance.ResumeBackgroundMusic();
            if(GameManager.Instance.DidTutorial())
                SceneManager.LoadScene(gameLayers.gameSceneNumber);
            else
                SceneManager.LoadScene(gameLayers.tutorialSceneNumber);
        }
        

       

        public void Activate(ScreenTexts textToRender)
        {
            
            
            oveshScript.StopMove();
            blurMaterial.SetFloat(Vector1Ccd8714A, 0f);

            DOTween.To(
                () => blurMaterial.GetFloat(Vector1Ccd8714A),
                x => blurMaterial.SetFloat(Vector1Ccd8714A, x),
                chosenBlurForScreen,
                fadeDurationForScreen
            ).SetEase(fadeEaseForScreen);
            
            

            
            if (textToRender == ScreenTexts.Victory)
            {
                ShowEndScreen(
                    winObjects,
                    winMessage,
                    winLettering,
                    winScreen,
                    winButton,
                    textToRender.GetText()
                );
            }
            else
            {
                ShowEndScreen(
                    loseObjects,
                    loseMessage,
                    loseLettering,
                    loseScreen,
                    loseButton,
                    textToRender.GetText()
                );
            }
            
        }
        
        private void ShowEndScreen(
            GameObject objectsToShow,
            TextMeshProUGUI messageText,
            Image lettering,
            Image screen,
            Button button,
            string message
        )
        {
            objectsToShow.SetActive(true);
            messageText.text = message;
            messageText.DOFade(1f, fadeDurationForMessage).SetEase(fadeEaseForMessage);
            lettering.DOFade(1f, fadeDurationForMessage).SetEase(fadeEaseForMessage);
            screen.DOFade(1f, fadeDurationForFinalImage).SetEase(fadeEaseForFinalImage);
            button.image.DOFade(1f, fadeDurationForFinalImage)
                .SetEase(fadeEaseForFinalImage)
                .OnComplete(() => button.interactable = true);
        }

        
    }
}
