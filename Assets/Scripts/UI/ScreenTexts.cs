namespace UI
{
    public enum ScreenTexts
    {
        OveshGotPlayer,
        Victory,
        PlayerIsTooHeavy,
        PlayerFall,
        PlayerFlewTooHigh
    }

    public static class ScreenTextsExtensions
    {
        public static string GetText(this ScreenTexts screenText)
        {
            return screenText switch
            {
                ScreenTexts.OveshGotPlayer => "Game Over! Ovesh got you! Press enter to play again",
                ScreenTexts.Victory => "You Won! Press enter to play again",
                ScreenTexts.PlayerIsTooHeavy => "אכלת יותר מידי מאכלים עם עובש :)",
                ScreenTexts.PlayerFall => "Game Over! You slipped off! Press enter to play again",
                ScreenTexts.PlayerFlewTooHigh => "Game Over! You flew too high! Press enter to play again",
                _ => ""
            };
        }
        
    }
}