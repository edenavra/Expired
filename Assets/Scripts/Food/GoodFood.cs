using UnityEngine;

namespace Food
{
    public class GoodFood: MonoBehaviour,IFood
    {
        public int Activate()
        {
            //Maybe Animation in future 
            Destroy(gameObject);
            return -1;
        }
    }
}