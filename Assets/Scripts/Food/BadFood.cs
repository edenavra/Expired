using System;
using Player;
using UnityEngine;

namespace Food
{
    public class BadFood : MonoBehaviour,IFood
    {
        public void Activate(Func<int, SickStates> controlPlayerSickness)
        {
            //Maybe Animation in future 
            Destroy(gameObject);
            controlPlayerSickness.Invoke(+1);
        }

        public int GetFoodType()
        {
            return 1;
        }
        
    }
}
