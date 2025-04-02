
using DefaultNamespace;
using TMPro;
using UI;
using UnityEngine;

public class GameManager: MonoSingleton<GameManager>
{
    private ReloadScreen _reloadScreen;
    private bool _didTutorial = false;

    public void WinGame()
    {
        _didTutorial = true;
    }
    
    public bool DidTutorial()
    {
        return _didTutorial;
    }
    public void LoadEndGame(ScreenTexts textToRender)
    {
        _reloadScreen.Activate(textToRender);
    }

    public void UpdateReloadScreen(ReloadScreen reloadScreen)
    {
        _reloadScreen = reloadScreen;
        reloadScreen.gameObject.SetActive(false);
    }
}