using UnityEngine;

namespace Utils
{
    public class CollisionDebugger : MonoBehaviour
    {
        void OnCollisionEnter2D(Collision2D other)
        {
            Debug.Log($"[DEBUG] {name} collided with: {other.gameObject.name}");
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log($"[DEBUG] {name} triggered by: {other.gameObject.name}");
        }
    }
}