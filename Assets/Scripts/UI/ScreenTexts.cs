namespace DefaultNamespace.UI
{
    public enum ScreenTexts
    {
        StartMessage,
        OveshGotPlayer,
        Victory,
        PlayerIsTooHeavy,
        PlayerFall,
        FlyGotPlayer,
        PlayerFlewTooHigh
    }

    public static class ScreenTextsExtensions
    {
        public static string GetText(this ScreenTexts screenText)
        {
            return screenText switch
            {
                ScreenTexts.StartMessage => "Press enter to start game!",
                ScreenTexts.OveshGotPlayer => "Game Over! Ovesh got you! Press enter to play again",
                ScreenTexts.Victory => "You Won! Press enter to play again",
                ScreenTexts.PlayerIsTooHeavy => "Game Over! You are too Heavy! Press enter to play again",
                ScreenTexts.PlayerFall => "Game Over! You slipped off! Press enter to play again",
                ScreenTexts.FlyGotPlayer => "Game Over! Fly Got you! Press enter to play again",
                ScreenTexts.PlayerFlewTooHigh => "Game Over! You flew too high! Press enter to play again",
                _ => ""
            };
        }
    }
}