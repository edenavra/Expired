using DefaultNamespace;
using DefaultNamespace.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager: MonoSingleton<GameManager>
{
    public ScreenTexts ScreenText {get; set;}

    void Awake()
    {
        ScreenText = ScreenTexts.StartMessage;
    }
    
}