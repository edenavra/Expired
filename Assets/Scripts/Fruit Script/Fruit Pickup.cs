using System;
using UnityEngine;

public class FruitPickup : MonoBehaviour
{
    [SerializeField] private PlatformManager platformManager;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            platformManager.OnPickup();
            Destroy(gameObject);
        }
    }
}
