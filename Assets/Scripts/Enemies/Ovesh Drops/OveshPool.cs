using System.Collections;
using Generics.MonoPool;
using UnityEngine;

namespace Enemies.Ovesh_Drops
{
    /**
 * This class is responsible for handling the player bullet pool.
 */
    public class OveshPool : MonoPool<OveshDropsMovement>
    {
    
        public override void Return(OveshDropsMovement drop)
        {
            StartCoroutine(WaitThenReturn(drop, 4f));
        }


        private IEnumerator WaitThenReturn(OveshDropsMovement drop, float delay)
        {
            yield return new WaitForSeconds(delay);
            base.Return(drop); // Now run the actual return logic
        }
    
    

    
    }
}