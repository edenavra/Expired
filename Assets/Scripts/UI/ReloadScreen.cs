using DefaultNamespace.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


namespace UI
{
    public class ReloadScreen : MonoBehaviour
    {
        
        [SerializeField] private TextMeshProUGUI message;
    
    
        void Start()
        {
            message.text = GameManager.Instance.ScreenText.GetText();
        }
    
        void Update()
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame) SceneManager.LoadScene("game");
        }
    }
}
