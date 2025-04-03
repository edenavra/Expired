using Generics.MonoPool;
using UnityEngine;

namespace Enemies.Ovesh_Drops
{
    public class OveshDropsMovement : MonoBehaviour,IPoolable
    {
        [SerializeField] private float fallSpeed = 2f;
        [SerializeField] GameLayers gameLayers;

        // public void Start()
        // {
        //     OveshPool.Instance.OnOveshDropHit += ImmediateReturn;
        // }
        //
        // public void OnDestroy()
        // {
        //     OveshPool.Instance.OnOveshDropHit -= ImmediateReturn;
        // }

        // Update is called once per frame
        void Update()
        {
            transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
        }
        // public void OnCollisionEnter2D(Collision2D other)
        // {
        //     OveshPool.Instance.ImmediateReturn(this);
        // }
        public void ReturnToPool()
            //after a delay, return the object to the pool
        {
            OveshPool.Instance.Return(this);
        }
        // private void ImmediateReturn()
        // {
        //     Debug.Log("Immediate return");
        //     OveshPool.Instance.ImmediateReturn(this);
        // }

        public void Reset()
        {
        }
    }
}
