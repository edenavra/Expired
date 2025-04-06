using System;
using Player;

namespace Food
{
    public interface IFood
    {
        public void Activate(Func<int, SickStates> controlPlayerSickness);

        public int GetFoodType();
    }
}