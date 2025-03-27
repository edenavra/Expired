using UnityEngine;

namespace Food
{
    public class BadFood : MonoBehaviour,IFood
    {
        public void Activate()
        {
            //Maybe Animation in future 
            Destroy(gameObject);
        }
    }
}
