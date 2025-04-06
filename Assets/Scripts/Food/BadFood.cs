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
            SoundManager.Instance.PlaySound(SoundManager.SoundType.EatBad, transform);
            Destroy(gameObject);
            controlPlayerSickness.Invoke(+1);
        }

        public int GetFoodType()
        {
            return 1;
        }
        
    }
}
