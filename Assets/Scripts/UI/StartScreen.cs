using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UI
{
    public class StartScreen:MonoBehaviour
    {
        [SerializeField] GameLayers gameLayers;
        [SerializeField] Button startButton;
        
        
        void Start()
        {
            startButton.onClick.AddListener(LoadGameScene);
        }

        private void LoadGameScene()
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame) SceneManager.LoadScene(gameLayers.tutorialSceneNumber);
        }
        
    }
}