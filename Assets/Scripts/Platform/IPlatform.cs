namespace Platform
{
    public interface IPlatform
    {
        public void UpdateOnPlatform(int playerFat);
        public void OnPlatformEnter();
        public void OnPlatformExit();
    }
}