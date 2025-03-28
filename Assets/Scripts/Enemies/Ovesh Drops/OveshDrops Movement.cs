using System;
using DefaultNamespace.MonoPool;
using UnityEngine;

public class OveshDropsMovement : MonoBehaviour,IPoolable
{
    [SerializeField] private float fallSpeed = 2f;
    [SerializeField] GameLayers gameLayers;
    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * (fallSpeed * Time.deltaTime);
    }
    public void OnCollisionEnter2D(Collision2D other)
    {
        OveshPool.Instance.ImmediateReturn(this);
    }
    public void ReturnToPool()
    //after a delay, return the object to the pool
    {
        OveshPool.Instance.Return(this);
    }

    public void Reset()
    {
    }
}
