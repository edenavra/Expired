using System;
using Player;

namespace Platform
{
    public interface IPlatform
    {
        public void UpdateOnPlatform(PlayerData playerData, PlayerMovement playerMovement, Func<float> changePlayerPhysics);
        public void OnPlatformEnter();
        public void OnPlatformExit(PlayerMovement playerMovement);
    }
}