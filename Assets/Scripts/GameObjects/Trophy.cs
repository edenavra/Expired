using System;
using UnityEngine;

public class Trophy : MonoBehaviour
{
   public void OnCollisionEnter2D(Collision2D other)
   {
      if (!other.gameObject.CompareTag("Player")) return;
      GameManager.Instance.WinGame();
      Destroy(gameObject);
   }
}
