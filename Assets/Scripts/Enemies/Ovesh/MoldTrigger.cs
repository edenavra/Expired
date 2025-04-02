using UnityEngine;

namespace Enemies.Ovesh
{
   public class MoldTrigger : MonoBehaviour
   {
      [SerializeField] private GameObject mold;
      bool _isMolded=false;

      public void OnTriggerEnter2D(Collider2D other)
      {
         if (!_isMolded)
         {
            mold.SetActive(true);
            _isMolded = true;
         }
      }
   }
}
