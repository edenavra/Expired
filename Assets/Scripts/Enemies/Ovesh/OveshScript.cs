using System.Collections;
using UnityEngine;

namespace Enemies.Ovesh
{
    public class OveshScript : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private float waitTime = 5f;

        private void Start()
        {
            StartCoroutine(MoveAfterDelay());
        }

        private IEnumerator MoveAfterDelay()
        {
            yield return new WaitForSeconds(waitTime);
            while (true)
            {
                transform.position += Vector3.right * (moveSpeed * Time.deltaTime);
                yield return null;
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            ActivateMoldGrowth(other);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            ActivateMoldGrowth(other);
        }

        private void ActivateMoldGrowth(Collider2D other)
        {
            PlatfOveshPart moldPart = other.GetComponent<PlatfOveshPart>();
            if (moldPart != null)
            {
                moldPart.Grow();
            }
        }
    }
}