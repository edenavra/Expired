using System;
using Player;
using UnityEngine;

namespace Food
{
    public class GoodFood: MonoBehaviour,IFood
    {
        public void Activate(Func<int, SickStates> controlPlayerSickness)
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.EatGood, transform);
            //Maybe Animation in future 
            Destroy(gameObject);
            controlPlayerSickness.Invoke(-1);
        }

        public int GetFoodType()
        {
            return -1;
        }
    }
}