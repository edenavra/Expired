using System;
using UnityEngine;

public class FruitPickup : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            PlatformManager.Instance.OnPickup();
            Destroy(gameObject);
        }
    }
}
