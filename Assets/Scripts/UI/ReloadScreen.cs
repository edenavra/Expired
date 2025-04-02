using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

using UnityEngine.SceneManagement;


namespace UI
{
    public class ReloadScreen : MonoBehaviour
    {
        
        [SerializeField] private TextMeshProUGUI message;
        [SerializeField] private GameObject blurPanel; 
        [SerializeField] private GameLayers gameLayers;
    
    
        void Start()
        {
            GameManager.Instance.UpdateReloadScreen(this);
        }
    
        void Update()
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                gameObject.SetActive(false);
                blurPanel.SetActive(false);
                message.gameObject.SetActive(false);
                if(GameManager.Instance.DidTutorial())
                    SceneManager.LoadScene(gameLayers.gameSceneNumber);
                else
                    SceneManager.LoadScene(gameLayers.tutorialSceneNumber);
            }
        }

        public void Activate(ScreenTexts textToRender)
        { 
            gameObject.SetActive(true);
            blurPanel.SetActive(true);
            message.gameObject.SetActive(true);
            message.text = textToRender.GetText();
        }
    }
}
