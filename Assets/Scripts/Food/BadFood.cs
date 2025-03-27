using UnityEngine;

namespace Food
{
    public class BadFood : MonoBehaviour,IFood
    {
        public int Activate()
        {
            //Maybe Animation in future 
            Destroy(gameObject);
            return 1;
        }
    }
}
