using System;
using Player;
using UnityEngine;

namespace Food
{
    public class BadFood : MonoBehaviour,IFood
    {
        public void Activate(Func<int, SickStates> controlPlayerFat)
        {
            //Maybe Animation in future 
            Destroy(gameObject);
            controlPlayerFat.Invoke(+1);
        }
    }
}
