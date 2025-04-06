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
                ScreenTexts.OveshGotPlayer => "אוי לא! תצטרך להיות זריז יותר :)",
                ScreenTexts.Victory => "You Won! Press enter to play again",
                ScreenTexts.PlayerIsTooHeavy => "אכלת יותר מידי מאכלים עם עובש :)",
                ScreenTexts.PlayerFall => "החלקת :)",
                ScreenTexts.PlayerFlewTooHigh => "פגעת בתקרה :)",
                _ => ""
            };
        }
        
    }
}