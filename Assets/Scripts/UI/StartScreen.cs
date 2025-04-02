using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace UI
{
    public class StartScreen:MonoBehaviour
    {
        [SerializeField] GameLayers gameLayers;
        
        
        void Update()
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame) SceneManager.LoadScene(gameLayers.tutorialSceneNumber);
        }
    }
}