using System;
using UnityEngine;

namespace Food
{
    public class BadFood : MonoBehaviour,IFood
    {
        public void Activate(Func<int, int> controlPlayerFat)
        {
            //Maybe Animation in future 
            Destroy(gameObject);
            controlPlayerFat.Invoke(+1);
        }
    }
}
