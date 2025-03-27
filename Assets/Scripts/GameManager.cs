
using DefaultNamespace.UI;
public class GameManager
{
    private static GameManager _instance;
    public static GameManager Instance => _instance ??= new GameManager();

    public ScreenTexts ScreenText { get; set; }
    
    private GameManager()
    {
        ScreenText = ScreenTexts.StartMessage;
    }
    
}